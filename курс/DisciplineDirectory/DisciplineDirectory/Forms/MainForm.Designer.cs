using System;
using System.Drawing;
using System.Windows.Forms;

namespace DisciplineDirectory.Forms
{
    public partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private ToolStrip toolStrip;
        private ToolStripButton btnAdd;
        private ToolStripButton btnEdit;
        private ToolStripButton btnDelete;
        private ToolStripSeparator sep1;
        private ToolStripButton btnRefresh;
        private ToolStripSeparator sep2;
        private ToolStripLabel lblUser;

        private Panel panelToolbar;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblCodeFilter;
        private ComboBox cmbCodeFilter;
        private Label lblTeacherFilter;
        private CheckedListBox clbTeacherFilter;
        private Label lblSpecialtyFilter;
        private CheckedListBox clbSpecialtyFilter;

        private Panel panelFilters;
        private Label lblFilterHint;
        private Button btnResetFilters;
        private Label lblCount;

        private DataGridView gridDisciplines;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblRole;

        private DataGridViewTextBoxColumn colDiscId;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colTeacher;
        private DataGridViewTextBoxColumn colSpecialty;
        private DataGridViewTextBoxColumn colHours;
        private DataGridViewTextBoxColumn colSemester;
        private DataGridViewTextBoxColumn colUpdated;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.toolStrip = new ToolStrip();
            this.btnAdd = new ToolStripButton();
            this.btnEdit = new ToolStripButton();
            this.btnDelete = new ToolStripButton();
            this.sep1 = new ToolStripSeparator();
            this.btnRefresh = new ToolStripButton();
            this.sep2 = new ToolStripSeparator();
            this.lblUser = new ToolStripLabel();

            this.panelToolbar = new Panel();
            this.lblSearch = new Label();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.lblCodeFilter = new Label();
            this.cmbCodeFilter = new ComboBox();
            this.lblTeacherFilter = new Label();
            this.clbTeacherFilter = new CheckedListBox();
            this.lblSpecialtyFilter = new Label();
            this.clbSpecialtyFilter = new CheckedListBox();

            this.panelFilters = new Panel();
            this.lblFilterHint = new Label();
            this.btnResetFilters = new Button();
            this.lblCount = new Label();

            this.gridDisciplines = new DataGridView();
            this.colDiscId = new DataGridViewTextBoxColumn();
            this.colCode = new DataGridViewTextBoxColumn();
            this.colName = new DataGridViewTextBoxColumn();
            this.colTeacher = new DataGridViewTextBoxColumn();
            this.colSpecialty = new DataGridViewTextBoxColumn();
            this.colHours = new DataGridViewTextBoxColumn();
            this.colSemester = new DataGridViewTextBoxColumn();
            this.colUpdated = new DataGridViewTextBoxColumn();

            this.statusStrip = new StatusStrip();
            this.lblStatus = new ToolStripStatusLabel();
            this.lblRole = new ToolStripStatusLabel();

            this.toolStrip.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDisciplines)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip.ImageScalingSize = new Size(20, 20);
            this.toolStrip.Items.AddRange(new ToolStripItem[] {
                this.btnAdd, this.btnEdit, this.btnDelete, this.sep1,
                this.btnRefresh, this.sep2, this.lblUser});
            this.toolStrip.Location = new Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Padding = new Padding(8, 4, 8, 4);
            this.toolStrip.Size = new Size(1240, 31);
            this.toolStrip.TabIndex = 0;
            //
            // btnAdd
            //
            this.btnAdd.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(90, 20);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.ToolTipText = "Добавить дисциплину (только администратор)";
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new Size(90, 20);
            this.btnEdit.Text = "Изменить";
            this.btnEdit.ToolTipText = "Изменить выбранную дисциплину (только администратор)";
            this.btnEdit.Click += new EventHandler(this.btnEdit_Click);
            //
            // btnDelete
            //
            this.btnDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(90, 20);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.ToolTipText = "Удалить выбранную дисциплину (только администратор)";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(90, 20);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            //
            // lblUser
            //
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new Size(200, 20);
            this.lblUser.Text = "";
            //
            // panelToolbar (поиск и фильтры по столбцам)
            //
            this.panelToolbar.BackColor = Color.FromArgb(245, 247, 250);
            this.panelToolbar.Controls.Add(this.clbSpecialtyFilter);
            this.panelToolbar.Controls.Add(this.lblSpecialtyFilter);
            this.panelToolbar.Controls.Add(this.clbTeacherFilter);
            this.panelToolbar.Controls.Add(this.lblTeacherFilter);
            this.panelToolbar.Controls.Add(this.cmbCodeFilter);
            this.panelToolbar.Controls.Add(this.lblCodeFilter);
            this.panelToolbar.Controls.Add(this.btnSearch);
            this.panelToolbar.Controls.Add(this.txtSearch);
            this.panelToolbar.Controls.Add(this.lblSearch);
            this.panelToolbar.Dock = DockStyle.Top;
            this.panelToolbar.Location = new Point(0, 31);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new Size(1240, 150);
            this.panelToolbar.TabIndex = 1;
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new Point(14, 8);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new Size(46, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Поиск:";
            //
            // txtSearch
            //
            this.txtSearch.Location = new Point(66, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new Size(220, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new EventHandler(this.txtSearch_TextChanged);
            //
            // btnSearch
            //
            this.btnSearch.Location = new Point(294, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(80, 27);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);
            //
            // lblCodeFilter
            //
            this.lblCodeFilter.AutoSize = true;
            this.lblCodeFilter.Location = new Point(14, 46);
            this.lblCodeFilter.Name = "lblCodeFilter";
            this.lblCodeFilter.Size = new Size(36, 17);
            this.lblCodeFilter.TabIndex = 3;
            this.lblCodeFilter.Text = "Код:";
            //
            // cmbCodeFilter
            //
            this.cmbCodeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCodeFilter.Location = new Point(14, 68);
            this.cmbCodeFilter.Name = "cmbCodeFilter";
            this.cmbCodeFilter.Size = new Size(140, 25);
            this.cmbCodeFilter.TabIndex = 4;
            this.cmbCodeFilter.SelectedIndexChanged += new EventHandler(this.cmbCodeFilter_SelectedIndexChanged);
            //
            // lblTeacherFilter
            //
            this.lblTeacherFilter.AutoSize = true;
            this.lblTeacherFilter.Location = new Point(176, 46);
            this.lblTeacherFilter.Name = "lblTeacherFilter";
            this.lblTeacherFilter.Size = new Size(98, 17);
            this.lblTeacherFilter.TabIndex = 5;
            this.lblTeacherFilter.Text = "Преподаватель:";
            //
            // clbTeacherFilter
            //
            this.clbTeacherFilter.BorderStyle = BorderStyle.FixedSingle;
            this.clbTeacherFilter.CheckOnClick = true;
            this.clbTeacherFilter.Font = new Font("Segoe UI", 8.5F);
            this.clbTeacherFilter.FormattingEnabled = true;
            this.clbTeacherFilter.IntegralHeight = false;
            this.clbTeacherFilter.Location = new Point(176, 68);
            this.clbTeacherFilter.Name = "clbTeacherFilter";
            this.clbTeacherFilter.Size = new Size(330, 78);
            this.clbTeacherFilter.TabIndex = 6;
            this.clbTeacherFilter.ItemCheck += new ItemCheckEventHandler(this.clbTeacherFilter_ItemCheck);
            //
            // lblSpecialtyFilter
            //
            this.lblSpecialtyFilter.AutoSize = true;
            this.lblSpecialtyFilter.Location = new Point(528, 46);
            this.lblSpecialtyFilter.Name = "lblSpecialtyFilter";
            this.lblSpecialtyFilter.Size = new Size(98, 17);
            this.lblSpecialtyFilter.TabIndex = 7;
            this.lblSpecialtyFilter.Text = "Специальность:";
            //
            // clbSpecialtyFilter
            //
            this.clbSpecialtyFilter.BorderStyle = BorderStyle.FixedSingle;
            this.clbSpecialtyFilter.CheckOnClick = true;
            this.clbSpecialtyFilter.Font = new Font("Segoe UI", 8.5F);
            this.clbSpecialtyFilter.FormattingEnabled = true;
            this.clbSpecialtyFilter.IntegralHeight = false;
            this.clbSpecialtyFilter.Location = new Point(528, 68);
            this.clbSpecialtyFilter.Name = "clbSpecialtyFilter";
            this.clbSpecialtyFilter.Size = new Size(400, 78);
            this.clbSpecialtyFilter.TabIndex = 8;
            this.clbSpecialtyFilter.ItemCheck += new ItemCheckEventHandler(this.clbSpecialtyFilter_ItemCheck);
            //
            // panelFilters (подсказка, сброс фильтров, счётчик записей)
            //
            this.panelFilters.BackColor = Color.FromArgb(233, 238, 245);
            this.panelFilters.Controls.Add(this.lblCount);
            this.panelFilters.Controls.Add(this.btnResetFilters);
            this.panelFilters.Controls.Add(this.lblFilterHint);
            this.panelFilters.Dock = DockStyle.Top;
            this.panelFilters.Location = new Point(0, 181);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new Size(1240, 30);
            this.panelFilters.TabIndex = 2;
            //
            // lblFilterHint
            //
            this.lblFilterHint.AutoSize = true;
            this.lblFilterHint.ForeColor = Color.FromArgb(70, 70, 70);
            this.lblFilterHint.Location = new Point(14, 6);
            this.lblFilterHint.Name = "lblFilterHint";
            this.lblFilterHint.Size = new Size(400, 17);
            this.lblFilterHint.TabIndex = 0;
            this.lblFilterHint.Text = "Отметьте значения в списках, чтобы отфильтровать таблицу. Сортировка — щелчок по заголовку столбца.";
            //
            // btnResetFilters
            //
            this.btnResetFilters.Location = new Point(730, 3);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new Size(150, 24);
            this.btnResetFilters.TabIndex = 1;
            this.btnResetFilters.Text = "Сбросить фильтры";
            this.btnResetFilters.UseVisualStyleBackColor = true;
            this.btnResetFilters.Click += new EventHandler(this.btnResetFilters_Click);
            //
            // lblCount
            //
            this.lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCount.ForeColor = Color.FromArgb(31, 58, 95);
            this.lblCount.Location = new Point(1000, 6);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new Size(228, 20);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "";
            this.lblCount.TextAlign = ContentAlignment.MiddleRight;
            //
            // gridDisciplines
            //
            this.gridDisciplines.AllowUserToAddRows = false;
            this.gridDisciplines.AllowUserToDeleteRows = false;
            this.gridDisciplines.AllowUserToResizeRows = false;
            this.gridDisciplines.AutoGenerateColumns = false;
            this.gridDisciplines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDisciplines.BackgroundColor = Color.White;
            this.gridDisciplines.BorderStyle = BorderStyle.None;
            this.gridDisciplines.ColumnHeadersHeight = 34;
            this.gridDisciplines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.gridDisciplines.Columns.AddRange(new DataGridViewColumn[] {
                this.colDiscId, this.colCode, this.colName, this.colTeacher,
                this.colSpecialty, this.colHours, this.colSemester, this.colUpdated});
            this.gridDisciplines.Dock = DockStyle.Fill;
            this.gridDisciplines.Location = new Point(0, 211);
            this.gridDisciplines.MultiSelect = false;
            this.gridDisciplines.Name = "gridDisciplines";
            this.gridDisciplines.ReadOnly = true;
            this.gridDisciplines.RowHeadersVisible = false;
            this.gridDisciplines.RowTemplate.Height = 28;
            this.gridDisciplines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridDisciplines.Size = new Size(1240, 467);
            this.gridDisciplines.TabIndex = 3;
            this.gridDisciplines.CellDoubleClick += new DataGridViewCellEventHandler(this.gridDisciplines_CellDoubleClick);
            this.gridDisciplines.ColumnHeaderMouseClick += new DataGridViewCellMouseEventHandler(this.gridDisciplines_ColumnHeaderMouseClick);
            this.gridDisciplines.SelectionChanged += new EventHandler(this.gridDisciplines_SelectionChanged);
            //
            // colDiscId (скрытая колонка с идентификатором)
            //
            this.colDiscId.DataPropertyName = "DisciplineId";
            this.colDiscId.HeaderText = "Id";
            this.colDiscId.Name = "colDiscId";
            this.colDiscId.ReadOnly = true;
            this.colDiscId.Visible = false;
            //
            // colCode
            //
            this.colCode.DataPropertyName = "Code";
            this.colCode.FillWeight = 65F;
            this.colCode.HeaderText = "Код";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            this.colCode.SortMode = DataGridViewColumnSortMode.Programmatic;
            //
            // colName
            //
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 200F;
            this.colName.HeaderText = "Название дисциплины";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = DataGridViewColumnSortMode.Programmatic;
            //
            // colTeacher
            //
            this.colTeacher.DataPropertyName = "TeacherName";
            this.colTeacher.FillWeight = 120F;
            this.colTeacher.HeaderText = "Преподаватель";
            this.colTeacher.Name = "colTeacher";
            this.colTeacher.ReadOnly = true;
            this.colTeacher.SortMode = DataGridViewColumnSortMode.Programmatic;
            //
            // colSpecialty
            //
            this.colSpecialty.DataPropertyName = "SpecialtyName";
            this.colSpecialty.FillWeight = 175F;
            this.colSpecialty.HeaderText = "Вид специальности";
            this.colSpecialty.Name = "colSpecialty";
            this.colSpecialty.ReadOnly = true;
            this.colSpecialty.SortMode = DataGridViewColumnSortMode.Programmatic;
            //
            // colHours
            //
            this.colHours.DataPropertyName = "Hours";
            this.colHours.FillWeight = 55F;
            this.colHours.HeaderText = "Часов";
            this.colHours.Name = "colHours";
            this.colHours.ReadOnly = true;
            this.colHours.SortMode = DataGridViewColumnSortMode.Programmatic;
            this.colHours.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //
            // colSemester
            //
            this.colSemester.DataPropertyName = "Semester";
            this.colSemester.FillWeight = 50F;
            this.colSemester.HeaderText = "Семестр";
            this.colSemester.Name = "colSemester";
            this.colSemester.ReadOnly = true;
            this.colSemester.SortMode = DataGridViewColumnSortMode.Programmatic;
            this.colSemester.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //
            // colUpdated
            //
            this.colUpdated.DataPropertyName = "UpdatedAt";
            this.colUpdated.FillWeight = 90F;
            this.colUpdated.HeaderText = "Изменено";
            this.colUpdated.Name = "colUpdated";
            this.colUpdated.ReadOnly = true;
            this.colUpdated.SortMode = DataGridViewColumnSortMode.Programmatic;
            this.colUpdated.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.lblStatus, this.lblRole });
            this.statusStrip.Location = new Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new Size(1240, 22);
            this.statusStrip.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatus.Size = new Size(1000, 17);
            this.lblStatus.Text = "Готово";
            //
            // lblRole
            //
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new Size(150, 17);
            this.lblRole.Text = "";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1240, 700);
            this.Controls.Add(this.gridDisciplines);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelToolbar);
            this.Controls.Add(this.toolStrip);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1000, 560);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Справочник дисциплин";
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDisciplines)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
