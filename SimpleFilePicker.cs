using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HHFeeder
{
    public class SimpleFilePicker : Form
    {
        public string SelectedFile { get; private set; } = string.Empty;

        private TextBox txtPath;
        private ListBox lst;
        private Button btnUp;
        private Button btnSelect;
        private Button btnCancel;

        public SimpleFilePicker(string initialDirectory, string filterPattern = "*.txt")
        {
            this.Text = "Selecionar arquivo";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(700, 420);

            txtPath = new TextBox() { Left = 8, Top = 8, Width = 560 };
            btnUp = new Button() { Left = 572, Top = 6, Width = 100, Text = "Up" };
            lst = new ListBox() { Left = 8, Top = 36, Width = 664, Height = 320 };
            btnSelect = new Button() { Left = 408, Top = 360, Width = 120, Text = "Selecionar" };
            btnCancel = new Button() { Left = 548, Top = 360, Width = 120, Text = "Cancelar" };

            this.Controls.Add(txtPath);
            this.Controls.Add(btnUp);
            this.Controls.Add(lst);
            this.Controls.Add(btnSelect);
            this.Controls.Add(btnCancel);

            btnUp.Click += BtnUp_Click;
            lst.DoubleClick += Lst_DoubleClick;
            btnSelect.Click += BtnSelect_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            string start = initialDirectory;
            if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
                start = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            LoadDirectory(start, filterPattern);
        }

        private void BtnSelect_Click(object? sender, EventArgs e)
        {
            var sel = lst.SelectedItem;
            if (sel == null)
            {
                MessageBox.Show("Selecione um arquivo da lista.");
                return;
            }

            string path = Path.Combine(txtPath.Text, sel.ToString());
            if (!File.Exists(path))
            {
                MessageBox.Show("Arquivo inválido.");
                return;
            }

            SelectedFile = path;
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
                LoadDirectory(path, "*.txt");
        }

        private void BtnUp_Click(object? sender, EventArgs e)
        {
            try
            {
                var parent = Directory.GetParent(txtPath.Text);
                if (parent != null)
                    LoadDirectory(parent.FullName, "*.txt");
            }
            catch { }
        }

        private void LoadDirectory(string path, string filter)
        {
            try
            {
                txtPath.Text = path;
                lst.Items.Clear();
                var dirs = Directory.GetDirectories(path).OrderBy(d => d).Select(d => Path.GetFileName(d));
                foreach (var d in dirs)
                    lst.Items.Add(d + "\\");

                var files = Directory.GetFiles(path, filter).OrderBy(f => f).Select(f => Path.GetFileName(f));
                foreach (var f in files)
                    lst.Items.Add(f);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar arquivos: " + ex.Message);
            }
        }
    }
}
