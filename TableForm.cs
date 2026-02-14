using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HHFeeder
{
    // Janela simples que representa a mesa (lista de mãos adicionadas)
    public class TableForm : Form
    {
        private RichTextBox txtHands;

        public TableForm(string title)
        {
            this.Text = title;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(945, 608);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.ShowIcon = true;
            this.TopMost = false; // não ficar topmost para evitar problemas com dialogs
            this.MinimumSize = new System.Drawing.Size(600, 400);

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtHands = new RichTextBox();
            txtHands.Multiline = true;
            txtHands.ReadOnly = true;
            txtHands.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtHands.WordWrap = false;
            txtHands.Font = new System.Drawing.Font("Consolas", 10);
            txtHands.Dock = DockStyle.Fill;
            txtHands.HideSelection = false;

            this.Controls.Add(txtHands);
        }

        // Adiciona uma mão (linhas) ao visualizador
        public void AddHand(string[] handLines)
        {
            if (handLines == null) return;
            var text = string.Join(Environment.NewLine, handLines);
            // adicionar 3 linhas em branco entre mãos
            AppendFormattedSafe(text + Environment.NewLine + Environment.NewLine + Environment.NewLine + Environment.NewLine);
        }

        // Substitui o conteúdo pelo conjunto de mãos fornecido (cada mão como array de linhas)
        public void SetHands(IEnumerable<string[]> hands)
        {
            if (hands == null)
            {
                SetFormattedTextSafe(string.Empty);
                return;
            }

            var sb = new StringBuilder();
            foreach (var hand in hands)
            {
                if (hand == null) continue;
                sb.AppendLine(string.Join(Environment.NewLine, hand));
                // adicionar 3 linhas em branco entre mãos
                sb.AppendLine();
                sb.AppendLine();
                sb.AppendLine();
            }

            SetFormattedTextSafe(sb.ToString());
        }

        private static readonly Regex _tokenSplitter = new(@"(\s+|[^\s]+)", RegexOptions.Compiled);
        private static readonly Regex _highlightRegex = new(@"(?i)\b(raises|bets|calls?|checks)\b|\b([2-9TJQKA][shdcSHDC])\b", RegexOptions.Compiled);

        private void AppendFormattedSafe(string text)
        {
            if (this.IsDisposed) return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => AppendFormattedSafe(text)));
                return;
            }

            // Append with formatting: split into tokens and apply color/bold
            var matches = _tokenSplitter.Matches(text);
            foreach (Match m in matches)
            {
                var token = m.Value;

                // whitespace: append directly
                if (string.IsNullOrWhiteSpace(token))
                {
                    txtHands.SelectionColor = System.Drawing.Color.Black;
                    txtHands.SelectionFont = txtHands.Font;
                    txtHands.AppendText(token);
                    continue;
                }

                // find keywords or cards inside the token and format parts
                var matchesInner = _highlightRegex.Matches(token);
                if (matchesInner.Count == 0)
                {
                    txtHands.SelectionColor = System.Drawing.Color.Black;
                    txtHands.SelectionFont = txtHands.Font;
                    txtHands.AppendText(token);
                }
                else
                {
                    int last = 0;
                    foreach (Match mm in matchesInner)
                    {
                        if (mm.Index > last)
                        {
                            var before = token.Substring(last, mm.Index - last);
                            txtHands.SelectionColor = System.Drawing.Color.Black;
                            txtHands.SelectionFont = txtHands.Font;
                            txtHands.AppendText(before);
                        }

                        // group1 = keyword, group2 = card
                        if (mm.Groups[1].Success)
                        {
                            var lower = mm.Groups[1].Value.ToLowerInvariant();
                            System.Drawing.Color col = System.Drawing.Color.Black;
                            if (lower == "raises") col = System.Drawing.Color.Red;
                            else if (lower == "bets") col = System.Drawing.Color.Orange;
                            else if (lower == "call" || lower == "calls") col = System.Drawing.Color.Green;
                            else if (lower == "checks") col = System.Drawing.Color.Blue;

                            txtHands.SelectionColor = col;
                            txtHands.SelectionFont = txtHands.Font;
                            txtHands.AppendText(mm.Value);
                        }
                        else if (mm.Groups[2].Success)
                        {
                            txtHands.SelectionColor = System.Drawing.Color.Black;
                            txtHands.SelectionFont = new System.Drawing.Font(txtHands.Font, System.Drawing.FontStyle.Bold);
                            txtHands.AppendText(mm.Value);
                            txtHands.SelectionFont = txtHands.Font;
                        }

                        last = mm.Index + mm.Length;
                    }

                    if (last < token.Length)
                    {
                        var rest = token.Substring(last);
                        txtHands.SelectionColor = System.Drawing.Color.Black;
                        txtHands.SelectionFont = txtHands.Font;
                        txtHands.AppendText(rest);
                    }
                }
            }

            // scroll to end
            txtHands.SelectionStart = txtHands.Text.Length;
            txtHands.ScrollToCaret();
        }

        private void SetFormattedTextSafe(string text)
        {
            if (this.IsDisposed) return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => SetFormattedTextSafe(text)));
                return;
            }

            txtHands.Clear();
            AppendFormattedSafe(text);
        }
    }
}
