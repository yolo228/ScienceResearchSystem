using System;
using System.Windows.Forms;

namespace ScienceResearchSystem
{
    public partial class FormAddPublication : Form
    {
        private TextBox txtTitle, txtJournal, txtDoi;
        private RichTextBox txtAbstract;
        private DateTimePicker dtpDate;
        private Button btnSave, btnCancel;

        public FormAddPublication()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtTitle = new TextBox { Location = new System.Drawing.Point(120, 20), Width = 250 };
            this.txtJournal = new TextBox { Location = new System.Drawing.Point(120, 60), Width = 250 };
            this.txtDoi = new TextBox { Location = new System.Drawing.Point(120, 100), Width = 250 };
            this.txtAbstract = new RichTextBox { Location = new System.Drawing.Point(120, 140), Width = 250, Height = 100 };
            this.dtpDate = new DateTimePicker { Location = new System.Drawing.Point(120, 260), Width = 150 };
            this.btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(120, 300), DialogResult = DialogResult.OK };
            this.btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(220, 300), DialogResult = DialogResult.Cancel };
            this.Controls.AddRange(new Control[] { txtTitle, txtJournal, txtDoi, txtAbstract, dtpDate, btnSave, btnCancel });
            this.Text = "Новая публикация";
            this.Size = new System.Drawing.Size(450, 400);
            btnSave.Click += (s, e) => { DatabaseHelper.AddPublication(txtTitle.Text, txtAbstract.Text, txtJournal.Text, dtpDate.Value, txtDoi.Text); };
        }
    }
}