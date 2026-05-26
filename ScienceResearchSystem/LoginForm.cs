using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ScienceResearchSystem
{
    public partial class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblStatus;

        public LoginForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(35, 35, 45); // тёмный фон
            DatabaseHelper.InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.lblStatus = new Label();
            this.SuspendLayout();

            // Настройка формы
            this.Text = "🔬 Научная система — вход";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Центрируем панель с контролами
            int centerX = (this.ClientSize.Width - 250) / 2;

            // Поле Email
            txtEmail.Location = new Point(centerX, 80);
            txtEmail.Size = new Size(250, 27);
            txtEmail.Font = new Font("Segoe UI", 11);
            txtEmail.Text = "ivan@science.ru";
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;

            // Поле пароля
            txtPassword.Location = new Point(centerX, 130);
            txtPassword.Size = new Size(250, 27);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "123";
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            // Кнопка входа
            btnLogin.Location = new Point(centerX + 75, 180);
            btnLogin.Size = new Size(100, 35);
            btnLogin.Text = "➡️ Вход";
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(0, 120, 212);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // Метка ошибки
            lblStatus.Location = new Point(centerX, 230);
            lblStatus.Size = new Size(250, 30);
            lblStatus.ForeColor = Color.LightCoral;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // Добавляем элементы
            this.Controls.Add(txtEmail);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblStatus);

            // Рисуем градиентный фон
            this.Paint += (sender, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(35, 35, 45), Color.FromArgb(20, 20, 30), 90f))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
                // Заголовок
                using (Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold))
                {
                    e.Graphics.DrawString("📚 Научный портал", titleFont, Brushes.White,
                        new PointF(centerX + 20, 25));
                }
            };

            this.ResumeLayout(false);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (DatabaseHelper.Login(txtEmail.Text.Trim(), txtPassword.Text))
            {
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                lblStatus.Text = "❌ Неверный email или пароль";
            }
        }
    }
}