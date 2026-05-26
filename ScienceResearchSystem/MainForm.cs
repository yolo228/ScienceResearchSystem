using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScienceResearchSystem
{
    public partial class MainForm : Form
    {
        private TabControl tabControl;
        private DataGridView dgvPublications, dgvPatents, dgvGrants, dgvSearch;
        private Button btnAddPublication, btnAddPatent, btnAddGrant, btnApprove, btnReject, btnSearch;
        private TextBox txtSearchKeyword;
        private Panel headerPanel;
        private Label lblUserInfo;

        public MainForm()
        {
            InitializeComponent();
            LoadData();
            ConfigureUIByRole();
            ApplyStyles();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(900, 500); // чтобы окно не сжимали слишком сильно
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "🔬 Научная система управления";
            this.BackColor = Color.FromArgb(245, 245, 250);

            // Верхняя панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(0, 51, 102)
            };
            lblUserInfo = new Label
            {
                Text = "Загрузка...",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 20),
                AutoSize = true
            };
            headerPanel.Controls.Add(lblUserInfo);

            // TabControl
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Padding = new Point(12, 5)
            };

            // Вкладки
            var tabPublications = new TabPage("📄 Публикации");
            var tabPatents = new TabPage("📜 Патенты");
            var tabGrants = new TabPage("💰 Заявки на гранты");
            var tabSearch = new TabPage("🔍 Поиск");

            // DataGridView
            dgvPublications = CreateStyledDataGrid();
            dgvPatents = CreateStyledDataGrid();
            dgvGrants = CreateStyledDataGrid();
            dgvSearch = CreateStyledDataGrid();

            // Кнопки
            btnAddPublication = CreateStyledButton("➕ Добавить публикацию", Color.FromArgb(40, 167, 69), 140);
            btnAddPatent = CreateStyledButton("📑 Добавить патент", Color.FromArgb(40, 167, 69), 140);
            btnAddGrant = CreateStyledButton("💸 Подать заявку", Color.FromArgb(40, 167, 69), 140);
            btnApprove = CreateStyledButton("✅ Одобрить", Color.FromArgb(0, 123, 255), 110);
            btnReject = CreateStyledButton("❌ Отклонить", Color.FromArgb(220, 53, 69), 110);

            // Панель для публикаций
            var pubPanel = new Panel { Dock = DockStyle.Top, Height = 45 };
            pubPanel.Controls.Add(btnAddPublication);
            pubPanel.Controls.Add(btnAddPatent);
            pubPanel.Controls.Add(btnAddGrant);
            btnAddPublication.Location = new Point(10, 8);
            btnAddPatent.Location = new Point(160, 8);
            btnAddGrant.Location = new Point(310, 8);
            tabPublications.Controls.Add(pubPanel);
            tabPublications.Controls.Add(dgvPublications);
            dgvPublications.Dock = DockStyle.Fill;

            // Панель для патентов
            var patentPanel = new Panel { Dock = DockStyle.Top, Height = 45 };
            patentPanel.Controls.Add(btnAddPatent);
            btnAddPatent.Location = new Point(10, 8);
            tabPatents.Controls.Add(patentPanel);
            tabPatents.Controls.Add(dgvPatents);
            dgvPatents.Dock = DockStyle.Fill;

            // Панель для грантов (исправлено: высота 50, кнопки 110 шириной)
            var grantPanel = new Panel { Dock = DockStyle.Top, Height = 50 };
            grantPanel.Controls.Add(btnApprove);
            grantPanel.Controls.Add(btnReject);
            btnApprove.Location = new Point(10, 10);
            btnReject.Location = new Point(130, 10); // 110 + 20 отступ
            tabGrants.Controls.Add(grantPanel);
            tabGrants.Controls.Add(dgvGrants);
            dgvGrants.Dock = DockStyle.Fill;

            // Панель поиска
            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtSearchKeyword = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(200, 27),
                Font = new Font("Segoe UI", 10),
                Text = "🔎 Введите ключевое слово...",
                ForeColor = Color.Gray
            };
            txtSearchKeyword.GotFocus += (sender, e) =>
            {
                if (txtSearchKeyword.Text == "🔎 Введите ключевое слово...")
                {
                    txtSearchKeyword.Text = "";
                    txtSearchKeyword.ForeColor = Color.Black;
                }
            };
            txtSearchKeyword.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearchKeyword.Text))
                {
                    txtSearchKeyword.Text = "🔎 Введите ключевое слово...";
                    txtSearchKeyword.ForeColor = Color.Gray;
                }
            };

            btnSearch = CreateStyledButton("Искать", Color.FromArgb(0, 123, 255), 80);
            btnSearch.Location = new Point(220, 8);
            btnSearch.Size = new Size(80, 30);
            btnSearch.Click += BtnSearch_Click;

            searchPanel.Controls.Add(txtSearchKeyword);
            searchPanel.Controls.Add(btnSearch);
            tabSearch.Controls.Add(searchPanel);
            tabSearch.Controls.Add(dgvSearch);
            dgvSearch.Dock = DockStyle.Fill;

            tabControl.Controls.AddRange(new TabPage[] { tabPublications, tabPatents, tabGrants, tabSearch });
            this.Controls.Add(tabControl);
            this.Controls.Add(headerPanel);

            // Подписки событий
            btnAddPublication.Click += BtnAddPublication_Click;
            btnAddPatent.Click += BtnAddPatent_Click;
            btnAddGrant.Click += BtnAddGrant_Click;
            btnApprove.Click += BtnApprove_Click;
            btnReject.Click += BtnReject_Click;
        }

        private DataGridView CreateStyledDataGrid()
        {
            var dgv = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 230, 240),
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Segoe UI", 9)
            };
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 51, 102);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 252);
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            return dgv;
        }

        private Button CreateStyledButton(string text, Color backColor, int width = 150)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(width, 30),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ApplyStyles()
        {
            string role = DatabaseHelper.CurrentUser["Role"].ToString();
            string fullName = DatabaseHelper.CurrentUser["FullName"].ToString();
            lblUserInfo.Text = $"👤 {fullName}  |  Роль: {GetRoleName(role)}";
            if (role == "Scientist") headerPanel.BackColor = Color.FromArgb(0, 70, 120);
            else if (role == "Head") headerPanel.BackColor = Color.FromArgb(80, 60, 140);
            else headerPanel.BackColor = Color.FromArgb(0, 100, 80);
        }

        private string GetRoleName(string role)
        {
            if (role == "Scientist") return "🔬 Учёный";
            if (role == "Head") return "📊 Руководитель";
            if (role == "Financier") return "💰 Финансист";
            return role;
        }

        private void LoadData()
        {
            dgvPublications.DataSource = DatabaseHelper.GetPublications();
            dgvPatents.DataSource = DatabaseHelper.GetPatents();
            dgvGrants.DataSource = DatabaseHelper.GetGrantApplications();
            // Автоподбор ширины
            dgvPublications.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvPatents.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvGrants.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void ConfigureUIByRole()
        {
            bool isScientist = DatabaseHelper.CurrentUser["Role"].ToString() == "Scientist";
            btnAddPublication.Visible = isScientist;
            btnAddPatent.Visible = isScientist;
            btnAddGrant.Visible = isScientist;
            btnApprove.Visible = !isScientist;
            btnReject.Visible = !isScientist;
        }

        private void BtnAddPublication_Click(object sender, EventArgs e)
        {
            string title = ShowInputDialog("📘 Название публикации:", "Добавление");
            if (string.IsNullOrEmpty(title)) return;
            string abstractText = ShowInputDialog("📄 Аннотация:", "Добавление");
            string journal = ShowInputDialog("📰 Журнал:", "Добавление");
            string doi = ShowInputDialog("🔗 DOI:", "Добавление");
            DatabaseHelper.AddPublication(title, abstractText, journal, DateTime.Now, doi);
            LoadData();
        }

        private void BtnAddPatent_Click(object sender, EventArgs e)
        {
            string title = ShowInputDialog("📜 Название патента:", "Добавление");
            if (string.IsNullOrEmpty(title)) return;
            string desc = ShowInputDialog("📝 Описание:", "Добавление");
            string number = ShowInputDialog("🔢 Номер патента:", "Добавление");
            DatabaseHelper.AddPatent(title, desc, number, DateTime.Now);
            LoadData();
        }

        private void BtnAddGrant_Click(object sender, EventArgs e)
        {
            string title = ShowInputDialog("💡 Название проекта:", "Добавление");
            if (string.IsNullOrEmpty(title)) return;
            string summary = ShowInputDialog("📋 Краткое описание:", "Добавление");
            decimal amount;
            if (!decimal.TryParse(ShowInputDialog("💰 Запрашиваемая сумма:", "Добавление"), out amount))
                amount = 0;
            DatabaseHelper.AddGrantApplication(title, summary, amount, DateTime.Now);
            LoadData();
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (dgvGrants.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для одобрения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int appId = Convert.ToInt32(dgvGrants.SelectedRows[0].Cells[0].Value);
            string amountStr = ShowInputDialog("💰 Одобренная сумма:", "Одобрение");
            decimal amount;
            if (!decimal.TryParse(amountStr, out amount)) amount = 0;
            string comments = ShowInputDialog("💬 Комментарий:", "Одобрение");
            int userId = Convert.ToInt32(DatabaseHelper.CurrentUser["UserId"]);
            DatabaseHelper.ApproveGrant(appId, amount, comments, userId);
            LoadData();
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            if (dgvGrants.SelectedRows.Count == 0) return;
            int appId = Convert.ToInt32(dgvGrants.SelectedRows[0].Cells[0].Value);
            string comments = ShowInputDialog("❌ Причина отказа:", "Отклонение");
            int userId = Convert.ToInt32(DatabaseHelper.CurrentUser["UserId"]);
            DatabaseHelper.RejectGrant(appId, comments, userId);
            LoadData();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text;
            if (string.IsNullOrWhiteSpace(keyword) || keyword == "🔎 Введите ключевое слово...")
                return;
            dgvSearch.DataSource = DatabaseHelper.GlobalSearch(keyword);
            tabControl.SelectedIndex = 3;
        }

        private string ShowInputDialog(string prompt, string title)
        {
            Form dialog = new Form();
            dialog.Text = title;
            dialog.Size = new Size(450, 180);
            dialog.StartPosition = FormStartPosition.CenterParent;
            Label label = new Label() { Left = 15, Top = 15, Text = prompt, Width = 400, Font = new Font("Segoe UI", 10) };
            TextBox textBox = new TextBox() { Left = 15, Top = 45, Width = 400, Font = new Font("Segoe UI", 10) };
            Button confirm = new Button() { Text = "OK", Left = 260, Width = 70, Top = 85, DialogResult = DialogResult.OK, BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button cancel = new Button() { Text = "Отмена", Left = 340, Width = 70, Top = 85, DialogResult = DialogResult.Cancel };
            dialog.Controls.Add(label);
            dialog.Controls.Add(textBox);
            dialog.Controls.Add(confirm);
            dialog.Controls.Add(cancel);
            dialog.AcceptButton = confirm;
            dialog.CancelButton = cancel;
            if (dialog.ShowDialog() == DialogResult.OK)
                return textBox.Text;
            else
                return null;
        }
    }
}