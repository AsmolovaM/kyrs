using System;
using System.Drawing;
using System.Windows.Forms;

namespace DisciplineDirectory.Forms
{
    public partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblError;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblSubtitle = new Label();
            this.lblTitle = new Label();
            this.lblLogin = new Label();
            this.txtLogin = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.chkShowPassword = new CheckBox();
            this.lblError = new Label();
            this.btnLogin = new Button();
            this.btnCancel = new Button();
            this.lblHint = new Label();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.BackColor = Color.FromArgb(31, 58, 95);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(420, 92);
            this.panelHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(250, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Справочник дисциплин";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = Color.FromArgb(199, 214, 232);
            this.lblSubtitle.Location = new Point(26, 56);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(160, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Авторизация в системе";
            //
            // lblLogin
            //
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new Point(32, 116);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new Size(47, 17);
            this.lblLogin.TabIndex = 1;
            this.lblLogin.Text = "Логин:";
            //
            // txtLogin
            //
            this.txtLogin.Font = new Font("Segoe UI", 10.5F);
            this.txtLogin.Location = new Point(32, 138);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(356, 27);
            this.txtLogin.TabIndex = 0;
            this.txtLogin.Text = "admin";
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(32, 180);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(54, 17);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Пароль:";
            //
            // txtPassword
            //
            this.txtPassword.Font = new Font("Segoe UI", 10.5F);
            this.txtPassword.Location = new Point(32, 202);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(356, 27);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // chkShowPassword
            //
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new Point(34, 238);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new Size(130, 21);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Показать пароль";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new EventHandler(this.chkShowPassword_CheckedChanged);
            //
            // lblError
            //
            this.lblError.ForeColor = Color.FromArgb(176, 42, 42);
            this.lblError.Location = new Point(32, 264);
            this.lblError.Name = "lblError";
            this.lblError.Size = new Size(356, 36);
            this.lblError.TabIndex = 8;
            this.lblError.Text = "";
            //
            // btnLogin
            //
            this.btnLogin.BackColor = Color.FromArgb(31, 58, 95);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(32, 306);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(170, 40);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new Point(218, 306);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(170, 40);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            //
            // lblHint
            //
            this.lblHint.ForeColor = Color.Gray;
            this.lblHint.Location = new Point(32, 360);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(356, 40);
            this.lblHint.TabIndex = 11;
            this.lblHint.Text = "Тестовые учётные записи:\r\nадминистратор — admin / admin123,  пользователь — user / user123";
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(420, 412);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.panelHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Вход в систему — Справочник дисциплин";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
