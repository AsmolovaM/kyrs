using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DisciplineDirectory.Data;
using DisciplineDirectory.Models;
using DisciplineDirectory.Services;

namespace DisciplineDirectory.Forms
{
    /// <summary>
    /// Главное окно: таблица-справочник, общий поиск, фильтры по столбцам
    /// и сортировка по любому столбцу. CRUD-доступен только роли Admin.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly DisciplineRepository _repository = new DisciplineRepository();
        private bool _suppressFilterEvents;

        /// <summary>Текущий столбец сортировки (имя поля представления).</summary>
        private string _sortColumn = "Name";
        private bool _sortDescending;

        /// <summary>Таймер «живого» поиска: запрос выполняется после паузы в наборе.</summary>
        private readonly Timer _searchTimer = new Timer();

        public MainForm()
        {
            InitializeComponent();

            _searchTimer.Interval = 400;
            _searchTimer.Tick += new EventHandler(_searchTimer_Tick);
        }

        /* ====================== Инициализация ============================== */

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyRolePermissions();
            LoadFilters();
            LoadDisciplines();
            UpdateStatus(string.Empty);
        }

        /// <summary>Разделение прав доступа по ролям.</summary>
        private void ApplyRolePermissions()
        {
            UserSession user = UserSession.Current;
            if (user == null)
            {
                Close();
                return;
            }

            bool isAdmin = user.IsAdmin;

            // CRUD доступен только администратору
            btnAdd.Enabled = isAdmin;
            btnEdit.Enabled = isAdmin;
            btnDelete.Enabled = isAdmin;

            btnAdd.ToolTipText = isAdmin
                ? "Добавить дисциплину"
                : "Недоступно: требуются права администратора";
            btnEdit.ToolTipText = isAdmin
                ? "Изменить выбранную дисциплину"
                : "Недоступно: требуются права администратора";
            btnDelete.ToolTipText = isAdmin
                ? "Удалить выбранную дисциплину"
                : "Недоступно: требуются права администратора";

            lblUser.Text = string.Format("  {0} — {1}", user.FullName, user.RoleTitle);
            lblRole.Text = string.Format("Роль: {0}", user.RoleTitle);
            Text = string.Format("Справочник дисциплин — {0} ({1})", user.Login, user.RoleTitle);

            if (!isAdmin)
            {
                statusStrip.BackColor = Color.FromArgb(252, 246, 231);
            }
        }

        /// <summary>Заполнить фильтры: коды, преподаватели, специальности.</summary>
        private void LoadFilters()
        {
            try
            {
                _suppressFilterEvents = true;

                // --- фильтр по коду (буквенные группы) ---
                object selectedCode = cmbCodeFilter.SelectedItem;
                List<string> groups = DisciplineCode.BuildGroupList(_repository.GetCodes());

                cmbCodeFilter.Items.Clear();
                cmbCodeFilter.Items.Add("Все коды");
                foreach (string group in groups) cmbCodeFilter.Items.Add(group);

                cmbCodeFilter.SelectedIndex = 0;
                if (selectedCode != null && cmbCodeFilter.Items.Contains(selectedCode))
                    cmbCodeFilter.SelectedItem = selectedCode;

                // --- фильтр по преподавателям (отметки сохраняются) ---
                List<int> checkedTeachers = GetCheckedIds(clbTeacherFilter);
                FillCheckedList(clbTeacherFilter, BuildTeacherItems(), checkedTeachers);

                // --- фильтр по специальностям (отметки сохраняются) ---
                List<int> checkedSpecialties = GetCheckedIds(clbSpecialtyFilter);
                FillCheckedList(clbSpecialtyFilter, BuildSpecialtyItems(), checkedSpecialties);
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить фильтры", ex);
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }

        private List<FilterItem> BuildTeacherItems()
        {
            var items = new List<FilterItem>();
            foreach (Teacher teacher in _repository.GetTeachers())
                items.Add(new FilterItem(teacher.TeacherId, teacher.FullName));
            return items;
        }

        private List<FilterItem> BuildSpecialtyItems()
        {
            var items = new List<FilterItem>();
            foreach (Specialty specialty in _repository.GetSpecialties())
                items.Add(new FilterItem(specialty.SpecialtyId, specialty.ToString()));
            return items;
        }

        private void FillCheckedList(CheckedListBox list, List<FilterItem> items, List<int> checkedIds)
        {
            list.BeginUpdate();
            list.Items.Clear();

            foreach (FilterItem item in items)
            {
                int index = list.Items.Add(item);
                if (checkedIds != null && checkedIds.Contains(item.Id))
                    list.SetItemChecked(index, true);
            }

            list.EndUpdate();
        }

        /* =========================== Данные =============================== */

        private void LoadDisciplines()
        {
            try
            {
                DisciplineQuery query = BuildQuery();
                DataTable table = _repository.GetAll(query);

                gridDisciplines.DataSource = table;
                UpdateSortGlyphs();

                lblCount.Text = string.Format("Показано записей: {0}", table.Rows.Count);
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить справочник", ex);
            }
        }

        /// <summary>Собрать параметры выборки из элементов управления.</summary>
        private DisciplineQuery BuildQuery()
        {
            var query = new DisciplineQuery();
            query.SearchText = txtSearch.Text.Trim();
            query.SortColumn = _sortColumn;
            query.SortDescending = _sortDescending;

            string group = cmbCodeFilter.SelectedIndex > 0
                ? Convert.ToString(cmbCodeFilter.SelectedItem)
                : string.Empty;
            query.CodeGroup = group;

            query.TeacherIds = GetCheckedIds(clbTeacherFilter);
            query.SpecialtyIds = GetCheckedIds(clbSpecialtyFilter);

            return query;
        }

        private static List<int> GetCheckedIds(CheckedListBox list)
        {
            var ids = new List<int>();
            foreach (object item in list.CheckedItems)
            {
                var filterItem = item as FilterItem;
                if (filterItem != null) ids.Add(filterItem.Id);
            }
            return ids;
        }

        /// <summary>Идентификатор выбранной в таблице дисциплины.</summary>
        private int? GetSelectedDisciplineId()
        {
            if (gridDisciplines.CurrentRow == null) return null;
            object value = gridDisciplines.CurrentRow.Cells["colDiscId"].Value;
            if (value == null || value == DBNull.Value) return null;
            return Convert.ToInt32(value);
        }

        private Discipline GetSelectedDiscipline()
        {
            int? id = GetSelectedDisciplineId();
            if (!id.HasValue) return null;
            return _repository.GetById(id.Value);
        }

        /* ====================== CRUD-операции ============================= */

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!EnsureAdmin()) return;

            using (var form = new DisciplineEditForm(null))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _repository.Insert(form.Discipline);
                    AfterDataChanged(string.Format("Добавлена запись «{0}».", form.Discipline.Name));
                }
                catch (Exception ex)
                {
                    ShowError("Не удалось добавить дисциплину", ex);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!EnsureAdmin()) return;
            EditSelected();
        }

        private void gridDisciplines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (EnsureAdmin()) EditSelected();
        }

        private void EditSelected()
        {
            Discipline selected = GetSelectedDiscipline();
            if (selected == null)
            {
                MessageBox.Show("Выберите дисциплину в таблице.", "Изменение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new DisciplineEditForm(selected))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _repository.Update(form.Discipline);
                    AfterDataChanged(string.Format("Запись «{0}» сохранена.", form.Discipline.Name));
                }
                catch (Exception ex)
                {
                    ShowError("Не удалось изменить дисциплину", ex);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureAdmin()) return;

            Discipline selected = GetSelectedDiscipline();
            if (selected == null)
            {
                MessageBox.Show("Выберите дисциплину для удаления.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                string.Format("Удалить дисциплину «{0}»?\nДействие нельзя отменить.", selected.Name),
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            try
            {
                _repository.Delete(selected.DisciplineId);
                AfterDataChanged(string.Format("Запись «{0}» удалена.", selected.Name));
            }
            catch (Exception ex)
            {
                ShowError("Не удалось удалить дисциплину", ex);
            }
        }

        private void AfterDataChanged(string message)
        {
            // список кодов мог измениться — обновляем и фильтры
            LoadFilters();
            LoadDisciplines();
            UpdateStatus(message);
        }

        /// <summary>
        /// Дополнительная (программная) проверка прав — страховка на случай,
        /// если кнопки будут случайно включены не в той роли.
        /// </summary>
        private bool EnsureAdmin()
        {
            UserSession user = UserSession.Current;
            if (user != null && user.IsAdmin) return true;

            MessageBox.Show(
                "Недостаточно прав. Изменять справочник может только пользователь с ролью «Администратор».",
                "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        /* ===================== Поиск и фильтры ============================ */

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_suppressFilterEvents) return;

            // живой поиск: выборка выполняется через 400 мс после последней клавиши
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void _searchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            ApplySearch();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            LoadDisciplines();
            UpdateStatus(string.IsNullOrEmpty(txtSearch.Text.Trim())
                ? string.Empty
                : string.Format("Поиск: «{0}»", txtSearch.Text.Trim()));
        }

        /// <summary>Enter в поле поиска запускает поиск.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && txtSearch.Focused)
            {
                ApplySearch();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmbCodeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressFilterEvents) return;
            LoadDisciplines();
            UpdateStatus(cmbCodeFilter.SelectedIndex > 0
                ? string.Format("Фильтр по коду: {0}", cmbCodeFilter.SelectedItem)
                : string.Empty);
        }

        private void clbTeacherFilter_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_suppressFilterEvents) return;

            // обязательно отложенно: значение e.NewValue ещё не применено к списку
            BeginInvoke(new MethodInvoker(delegate
            {
                LoadDisciplines();
                UpdateStatus(DescribeColumnFilters());
            }));
        }

        private void clbSpecialtyFilter_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_suppressFilterEvents) return;

            BeginInvoke(new MethodInvoker(delegate
            {
                LoadDisciplines();
                UpdateStatus(DescribeColumnFilters());
            }));
        }

        private string DescribeColumnFilters()
        {
            var parts = new List<string>();

            if (cmbCodeFilter.SelectedIndex > 0)
                parts.Add(string.Format("код: {0}", cmbCodeFilter.SelectedItem));

            int teachers = clbTeacherFilter.CheckedItems.Count;
            if (teachers > 0) parts.Add(string.Format("преподавателей: {0}", teachers));

            int specialties = clbSpecialtyFilter.CheckedItems.Count;
            if (specialties > 0) parts.Add(string.Format("специальностей: {0}", specialties));

            return parts.Count == 0
                ? string.Empty
                : "Фильтры — " + string.Join(", ", parts.ToArray()) + ".";
        }

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            _suppressFilterEvents = true;
            try
            {
                txtSearch.Text = string.Empty;
                cmbCodeFilter.SelectedIndex = 0;

                for (int i = 0; i < clbTeacherFilter.Items.Count; i++)
                    clbTeacherFilter.SetItemChecked(i, false);

                for (int i = 0; i < clbSpecialtyFilter.Items.Count; i++)
                    clbSpecialtyFilter.SetItemChecked(i, false);
            }
            finally
            {
                _suppressFilterEvents = false;
            }

            LoadDisciplines();
            UpdateStatus("Фильтры сброшены.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFilters();
            LoadDisciplines();
            UpdateStatus("Данные обновлены.");
        }

        /* ========================= Сортировка ============================= */

        /// <summary>Щелчок по заголовку столбца: сортировка по возрастанию/убыванию.</summary>
        private void gridDisciplines_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            DataGridViewColumn column = gridDisciplines.Columns[e.ColumnIndex];

            string field = GetSortField(column.Name);
            if (field == null) return; // служебная колонка Id не сортируется

            if (_sortColumn == field)
                _sortDescending = !_sortDescending;
            else
            {
                _sortColumn = field;
                _sortDescending = false;
            }

            LoadDisciplines();
            UpdateStatus(string.Format("Сортировка: {0} ({1}).",
                column.HeaderText,
                _sortDescending ? "по убыванию" : "по возрастанию"));
        }

        /// <summary>Имя колонки таблицы → имя поля в запросе.</summary>
        private static string GetSortField(string columnName)
        {
            switch (columnName)
            {
                case "colCode": return "Code";
                case "colName": return "Name";
                case "colTeacher": return "TeacherName";
                case "colSpecialty": return "SpecialtyName";
                case "colHours": return "Hours";
                case "colSemester": return "Semester";
                case "colUpdated": return "UpdatedAt";
                default: return null;
            }
        }

        /// <summary>Стрелка в заголовке столбца, по которому идёт сортировка.</summary>
        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn column in gridDisciplines.Columns)
            {
                string field = GetSortField(column.Name);
                if (field == null) continue;

                column.HeaderCell.SortGlyphDirection = (field == _sortColumn)
                    ? (_sortDescending ? SortOrder.Descending : SortOrder.Ascending)
                    : SortOrder.None;
            }
        }

        /* ========================== Служебное ============================= */

        private void gridDisciplines_SelectionChanged(object sender, EventArgs e)
        {
            Discipline selected = GetSelectedDiscipline();
            if (selected == null) return;

            UpdateStatus(string.Format("{0} • Преподаватель: {1} • {2} ч. • {3}",
                selected.Name, selected.TeacherName, selected.Hours, selected.SpecialtyCode));
        }

        private void UpdateStatus(string message)
        {
            int count;
            int totalHours;
            try
            {
                _repository.GetSummary(out count, out totalHours);
            }
            catch
            {
                count = 0;
                totalHours = 0;
            }

            string summary = string.Format("Всего дисциплин: {0}   |   Суммарно часов: {1}", count, totalHours);
            lblStatus.Text = string.IsNullOrEmpty(message) ? summary : message + "   |   " + summary;
        }

        private void ShowError(string title, Exception ex)
        {
            MessageBox.Show(title + ":\n\n" + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Элемент списка фильтра: идентификатор + подпись.</summary>
        private class FilterItem
        {
            public FilterItem(int id, string text)
            {
                Id = id;
                Text = text ?? string.Empty;
            }

            public int Id { get; private set; }
            public string Text { get; private set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
