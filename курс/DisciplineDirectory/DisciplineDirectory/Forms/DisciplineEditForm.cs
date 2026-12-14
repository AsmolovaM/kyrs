using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DisciplineDirectory.Data;
using DisciplineDirectory.Models;
using DisciplineDirectory.Services;

namespace DisciplineDirectory.Forms
{
    /// <summary>
    /// Форма добавления/редактирования дисциплины.
    /// Если передана существующая дисциплина — режим редактирования,
    /// если null — режим добавления.
    /// </summary>
    public partial class DisciplineEditForm : Form
    {
        private readonly DisciplineRepository _repository = new DisciplineRepository();

        /// <summary>Сущность, которую увидит вызывающая форма после OK.</summary>
        public Discipline Discipline { get; private set; }

        public DisciplineEditForm(Discipline discipline)
        {
            InitializeComponent();

            Discipline = discipline == null
                ? new Discipline { Hours = 36 }
                : discipline.Clone();

            bool isNew = discipline == null;
            lblHeader.Text = isNew ? "Новая дисциплина" : "Редактирование дисциплины";
            Text = isNew ? "Добавление дисциплины" : "Изменение дисциплины";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                LoadComboBoxes();
                FillFields();
                UpdateCodePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочники:\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadComboBoxes()
        {
            List<Teacher> teachers = _repository.GetTeachers();
            cmbTeacher.DataSource = teachers;
            cmbTeacher.DisplayMember = "FullName";
            cmbTeacher.ValueMember = "TeacherId";

            List<Specialty> specialties = _repository.GetSpecialties();
            cmbSpecialty.DataSource = specialties;
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
        }

        private void FillFields()
        {
            // --- код: буквенная группа из списка + номер вручную ---
            string group, number;
            DisciplineCode.Split(Discipline.Code, out group, out number);

            List<string> groups = DisciplineCode.BuildGroupList(_repository.GetCodes());
            if (group.Length > 0 && !groups.Contains(group)) groups.Add(group);

            cmbCodeGroup.Items.Clear();
            cmbCodeGroup.Items.AddRange(groups.ToArray());
            cmbCodeGroup.SelectedItem = group.Length > 0
                ? (object)group
                : (groups.Count > 0 ? groups[0] : null);

            txtCodeNumber.Text = number;

            // --- остальные поля ---
            txtName.Text = Discipline.Name;

            if (Discipline.TeacherId > 0)
                cmbTeacher.SelectedValue = Discipline.TeacherId;
            if (Discipline.SpecialtyId > 0)
                cmbSpecialty.SelectedValue = Discipline.SpecialtyId;

            decimal hours = Discipline.Hours;
            if (hours < numHours.Minimum) hours = numHours.Minimum;
            if (hours > numHours.Maximum) hours = numHours.Maximum;
            numHours.Value = hours;

            cmbSemester.SelectedIndex = Discipline.Semester.HasValue
                ? Math.Min(Discipline.Semester.Value, cmbSemester.Items.Count - 1)
                : 0;
        }

        /// <summary>Итоговый код, который попадёт в базу: «МДК 01.01».</summary>
        private string BuildCode()
        {
            return DisciplineCode.Combine(Convert.ToString(cmbCodeGroup.SelectedItem), txtCodeNumber.Text);
        }

        private void UpdateCodePreview()
        {
            string code = BuildCode();
            lblCodeExample.Text = code.Length == 0 ? "(код не задан)" : "→ " + code;
        }

        private void cmbCodeGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCodePreview();
            lblValidation.Text = string.Empty;
        }

        private void txtCodeNumber_TextChanged(object sender, EventArgs e)
        {
            UpdateCodePreview();
            lblValidation.Text = string.Empty;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            lblValidation.Text = string.Empty;

            Discipline.Code = BuildCode();
            Discipline.Name = txtName.Text.Trim();
            Discipline.Hours = (int)numHours.Value;

            var teacher = cmbTeacher.SelectedItem as Teacher;
            Discipline.TeacherId = teacher == null ? 0 : teacher.TeacherId;

            var specialty = cmbSpecialty.SelectedItem as Specialty;
            Discipline.SpecialtyId = specialty == null ? 0 : specialty.SpecialtyId;

            Discipline.Semester = cmbSemester.SelectedIndex <= 0
                ? (int?)null
                : cmbSemester.SelectedIndex;

            // Простые проверки полей кода — до общей валидации
            if (cmbCodeGroup.SelectedItem == null)
            {
                lblValidation.Text = "• Выберите буквенную часть кода (например, МДК).";
                cmbCodeGroup.Focus();
                return;
            }

            string number = txtCodeNumber.Text.Trim();
            if (number.Length == 0)
            {
                lblValidation.Text = "• Введите цифровую часть кода, например 01.01.";
                txtCodeNumber.Focus();
                return;
            }

            int digitCount = 0;
            foreach (char c in number)
            {
                if (char.IsDigit(c)) continue;
                if (c == '.' || c == '-') continue;

                lblValidation.Text = "• В номере кода допустимы только цифры, точка и дефис.";
                txtCodeNumber.Focus();
                return;
            }

            foreach (char c in number)
                if (char.IsDigit(c)) digitCount++;

            if (digitCount == 0)
            {
                lblValidation.Text = "• В номере кода должна быть хотя бы одна цифра.";
                txtCodeNumber.Focus();
                return;
            }

            // Валидация на уровне бизнес-логики (отдельный класс)
            List<string> errors = ValidationService.Validate(Discipline);
            if (errors.Count > 0)
            {
                lblValidation.Text = "• " + string.Join("\n• ", errors.ToArray());
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
