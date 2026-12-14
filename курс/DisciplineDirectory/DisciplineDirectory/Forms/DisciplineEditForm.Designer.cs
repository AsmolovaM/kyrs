using System;
using System.Drawing;
using System.Windows.Forms;

namespace DisciplineDirectory.Forms
{
    public partial class DisciplineEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblCode;
        private ComboBox cmbCodeGroup;
        private TextBox txtCodeNumber;
        private Label lblCodeExample;
        private Label lblName;
        private TextBox txtName;
        private Label lblTeacher;
        private ComboBox cmbTeacher;
        private Label lblSpecialty;
        private ComboBox cmbSpecialty;
        private Label lblHours;
        private NumericUpDown numHours;
        private Label lblSemester;
        private ComboBox cmbSemester;
        private Label lblValidation;
        private Button btnSave;
        private Button btnCancel;
        private Panel panelHeader;
        private Label lblHeader;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblHeader = new Label();
            this.lblCode = new Label();
            this.cmbCodeGroup = new ComboBox();
            this.txtCodeNumber = new TextBox();
            this.lblCodeExample = new Label();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblTeacher = new Label();
            this.cmbTeacher = new ComboBox();
            this.lblSpecialty = new Label();
            this.cmbSpecialty = new ComboBox();
            this.lblHours = new Label();
            this.numHours = new NumericUpDown();
            this.lblSemester = new Label();
            this.cmbSemester = new ComboBox();
            this.lblValidation = new Label();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).BeginInit();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.BackColor = Color.FromArgb(31, 58, 95);
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(470, 58);
            this.panelHeader.TabIndex = 0;
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Location = new Point(20, 16);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new Size(240, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Дисциплина";
            //
            // lblCode
            //
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new Point(24, 80);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new Size(36, 17);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Код (группа и номер):";
            //
            // cmbCodeGroup (буквенная часть кода: ОП, МДК, ОГСЭ)
            //
            this.cmbCodeGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCodeGroup.Location = new Point(24, 102);
            this.cmbCodeGroup.Name = "cmbCodeGroup";
            this.cmbCodeGroup.Size = new Size(120, 25);
            this.cmbCodeGroup.TabIndex = 0;
            this.cmbCodeGroup.SelectedIndexChanged += new EventHandler(this.cmbCodeGroup_SelectedIndexChanged);
            //
            // txtCodeNumber (цифровая часть кода: 01.01)
            //
            this.txtCodeNumber.Location = new Point(152, 102);
            this.txtCodeNumber.MaxLength = 15;
            this.txtCodeNumber.Name = "txtCodeNumber";
            this.txtCodeNumber.Size = new Size(110, 25);
            this.txtCodeNumber.TabIndex = 1;
            this.txtCodeNumber.TextChanged += new EventHandler(this.txtCodeNumber_TextChanged);
            //
            // lblCodeExample (предпросмотр итогового кода)
            //
            this.lblCodeExample.ForeColor = Color.FromArgb(110, 110, 110);
            this.lblCodeExample.Location = new Point(270, 106);
            this.lblCodeExample.Name = "lblCodeExample";
            this.lblCodeExample.Size = new Size(176, 20);
            this.lblCodeExample.TabIndex = 3;
            this.lblCodeExample.Text = "";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(24, 142);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(160, 17);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Название дисциплины *";
            //
            // txtName
            //
            this.txtName.Location = new Point(24, 164);
            this.txtName.MaxLength = 200;
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(422, 25);
            this.txtName.TabIndex = 2;
            //
            // lblTeacher
            //
            this.lblTeacher.AutoSize = true;
            this.lblTeacher.Location = new Point(24, 204);
            this.lblTeacher.Name = "lblTeacher";
            this.lblTeacher.Size = new Size(98, 17);
            this.lblTeacher.TabIndex = 5;
            this.lblTeacher.Text = "Преподаватель *";
            //
            // cmbTeacher
            //
            this.cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTeacher.Location = new Point(24, 226);
            this.cmbTeacher.Name = "cmbTeacher";
            this.cmbTeacher.Size = new Size(422, 25);
            this.cmbTeacher.TabIndex = 3;
            //
            // lblSpecialty
            //
            this.lblSpecialty.AutoSize = true;
            this.lblSpecialty.Location = new Point(24, 266);
            this.lblSpecialty.Name = "lblSpecialty";
            this.lblSpecialty.Size = new Size(140, 17);
            this.lblSpecialty.TabIndex = 7;
            this.lblSpecialty.Text = "Вид специальности *";
            //
            // cmbSpecialty
            //
            this.cmbSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSpecialty.Location = new Point(24, 288);
            this.cmbSpecialty.Name = "cmbSpecialty";
            this.cmbSpecialty.Size = new Size(422, 25);
            this.cmbSpecialty.TabIndex = 4;
            //
            // lblHours
            //
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new Point(24, 328);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new Size(130, 17);
            this.lblHours.TabIndex = 9;
            this.lblHours.Text = "Количество часов *";
            //
            // numHours
            //
            this.numHours.Location = new Point(24, 350);
            this.numHours.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numHours.Name = "numHours";
            this.numHours.Size = new Size(160, 25);
            this.numHours.TabIndex = 5;
            this.numHours.TextAlign = HorizontalAlignment.Right;
            this.numHours.Value = new decimal(new int[] { 36, 0, 0, 0 });
            //
            // lblSemester
            //
            this.lblSemester.AutoSize = true;
            this.lblSemester.Location = new Point(212, 328);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new Size(66, 17);
            this.lblSemester.TabIndex = 11;
            this.lblSemester.Text = "Семестр:";
            //
            // cmbSemester
            //
            this.cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSemester.Items.AddRange(new object[] { "—", "1", "2", "3", "4", "5", "6", "7", "8" });
            this.cmbSemester.Location = new Point(212, 350);
            this.cmbSemester.Name = "cmbSemester";
            this.cmbSemester.Size = new Size(90, 25);
            this.cmbSemester.TabIndex = 6;
            //
            // lblValidation
            //
            this.lblValidation.ForeColor = Color.FromArgb(176, 42, 42);
            this.lblValidation.Location = new Point(24, 388);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new Size(422, 52);
            this.lblValidation.TabIndex = 13;
            this.lblValidation.Text = "";
            //
            // btnSave
            //
            this.btnSave.BackColor = Color.FromArgb(31, 58, 95);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(192, 452);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(150, 38);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new Point(352, 452);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(94, 38);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            //
            // DisciplineEditForm
            //
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(470, 508);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblValidation);
            this.Controls.Add(this.cmbSemester);
            this.Controls.Add(this.lblSemester);
            this.Controls.Add(this.numHours);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.cmbSpecialty);
            this.Controls.Add(this.lblSpecialty);
            this.Controls.Add(this.cmbTeacher);
            this.Controls.Add(this.lblTeacher);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCodeExample);
            this.Controls.Add(this.txtCodeNumber);
            this.Controls.Add(this.cmbCodeGroup);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.panelHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DisciplineEditForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Дисциплина";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
