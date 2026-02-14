using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HHFeeder
{
    public class SimpleFolderPicker : Form
    {
        public string SelectedPath { get; private set; } = string.Empty;

        private TextBox txtPath;
        private ListBox lst;
        private Button btnUp;
        private Button btnSelect;
        private Button btnCancel;

        public SimpleFolderPicker(string initialPath)
        {
            this.Text = "Selecionar pasta";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(600, 400);

            txtPath = new TextBox() { Left = 8, Top = 8, Width = 480 };
            btnUp = new Button() { Left = 496, Top = 6, Width = 80, Text = "Up" };
            lst = new ListBox() { Left = 8, Top = 36, Width = 568, Height = 280 };
            btnSelect = new Button() { Left = 308, Top = 332, Width = 120, Text = "Selecionar" };
            btnCancel = new Button() { Left = 436, Top = 332, Width = 120, Text = "Cancelar" };

            this.Controls.Add(txtPath);
            this.Controls.Add(btnUp);
            this.Controls.Add(lst);
            this.Controls.Add(btnSelect);
            this.Controls.Add(btnCancel);

            btnUp.Click += BtnUp_Click;
            lst.DoubleClick += Lst_DoubleClick;
            btnSelect.Click += BtnSelect_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            string start = initialPath;
            if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
                start = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            LoadDirectory(start);
        }

        private void BtnSelect_Click(object? sender, EventArgs e)
        {
            SelectedPath = txtPath.Text;
            if (!Directory.Exists(SelectedPath))
            {
                MessageBox.Show("Pasta inválida.");
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Lst_DoubleClick(object? sender, EventArgs e)
        {
            if (lst.SelectedItem == null) return;
            string sel = lst.SelectedItem.ToString();
            if (sel == null) return;
            string path = Path.Combine(txtPath.Text, sel);
            if (Directory.Exists(path))
                LoadDirectory(path);
        }

        private void BtnUp_Click(object? sender, EventArgs e)
        {
            try
            {
                var parent = Directory.GetParent(txtPath.Text);
                if (parent != null)
                    LoadDirectory(parent.FullName);
            }
            catch { }
        }

        private void LoadDirectory(string path)
        {
            try
            {
                txtPath.Text = path;
                lst.Items.Clear();
                var dirs = Directory.GetDirectories(path).OrderBy(d => d).Select(d => Path.GetFileName(d));
                foreach (var d in dirs)
                    lst.Items.Add(d);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar pastas: " + ex.Message);
            }
        }
    }
}
