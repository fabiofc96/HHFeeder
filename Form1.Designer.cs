namespace HHFeeder
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnSelectHH = new Button();
            txtHHPath = new TextBox();
            btnSelectOutput = new Button();
            txtOutputPath = new TextBox();
            btnStart = new Button();
            btnAddHand = new Button();
            lblTableName = new Label();
            lblTotalHands = new Label();
            lblCurrentHand = new Label();
            lblAddedHands = new Label();
            SuspendLayout();
            // 
            // btnSelectHH
            // 
            btnSelectHH.Location = new Point(12, 12);
            btnSelectHH.Name = "btnSelectHH";
            btnSelectHH.Size = new Size(150, 30);
            btnSelectHH.TabIndex = 0;
            btnSelectHH.Text = "Selecionar HH";
            btnSelectHH.UseVisualStyleBackColor = true;
            btnSelectHH.Click += btnSelectHH_Click;
            // 
            // txtHHPath
            // 
            txtHHPath.Location = new Point(168, 17);
            txtHHPath.Name = "txtHHPath";
            txtHHPath.ReadOnly = true;
            txtHHPath.Size = new Size(400, 23);
            txtHHPath.TabIndex = 1;
            // 
            // btnSelectOutput
            // 
            btnSelectOutput.Location = new Point(12, 58);
            btnSelectOutput.Name = "btnSelectOutput";
            btnSelectOutput.Size = new Size(150, 30);
            btnSelectOutput.TabIndex = 2;
            btnSelectOutput.Text = "Pasta de Saída";
            btnSelectOutput.UseVisualStyleBackColor = true;
            btnSelectOutput.Click += btnSelectOutput_Click;
            // 
            // txtOutputPath
            // 
            txtOutputPath.Location = new Point(168, 63);
            txtOutputPath.Name = "txtOutputPath";
            txtOutputPath.ReadOnly = true;
            txtOutputPath.Size = new Size(400, 23);
            txtOutputPath.TabIndex = 3;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 98);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(150, 30);
            btnStart.TabIndex = 10;
            btnStart.Text = "Iniciar";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnRestart
            // 
            btnRestart = new Button();
            btnRestart.Location = new Point(168, 98);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(150, 30);
            btnRestart.TabIndex = 11;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnAddHand
            // 
            btnAddHand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAddHand.Location = new Point(12, 217);
            btnAddHand.Name = "btnAddHand";
            btnAddHand.Size = new Size(556, 40);
            btnAddHand.TabIndex = 4;
            btnAddHand.Text = "Adicionar Próxima Mão";
            btnAddHand.UseVisualStyleBackColor = true;
            btnAddHand.Click += btnAddHand_Click;
            // 
            // lblTableName
            // 
            lblTableName.AutoSize = true;
            lblTableName.Location = new Point(12, 140);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(46, 15);
            lblTableName.TabIndex = 5;
            lblTableName.Text = "Mesa: -";
            // 
            // lblTotalHands
            // 
            lblTotalHands.AutoSize = true;
            lblTotalHands.Location = new Point(12, 165);
            lblTotalHands.Name = "lblTotalHands";
            lblTotalHands.Size = new Size(92, 15);
            lblTotalHands.TabIndex = 6;
            lblTotalHands.Text = "Total de mãos: 0";
            // 
            // lblCurrentHand (numeric removed)
            // (removed - replaced by cards label)
            // 
            // lblAddedHands
            // 
            lblAddedHands.AutoSize = true;
            lblAddedHands.Location = new Point(380, 165);
            lblAddedHands.Name = "lblAddedHands";
            lblAddedHands.Size = new Size(84, 15);
            lblAddedHands.TabIndex = 8;
            lblAddedHands.Text = "Adicionadas: 0";
            // 
            
            // lblCurrentHandCards
            // 
            lblCurrentHandCards = new Label();
            lblCurrentHandCards.AutoSize = true;
            lblCurrentHandCards.Location = new Point(12, 190);
            lblCurrentHandCards.Name = "lblCurrentHandCards";
            lblCurrentHandCards.Size = new Size(120, 15);
            lblCurrentHandCards.TabIndex = 11;
            lblCurrentHandCards.Text = "Mão atual: -";
            // 
            // lblNextHandCards
            // 
            lblNextHandCards = new Label();
            lblNextHandCards.AutoSize = true;
            lblNextHandCards.Location = new Point(200, 190);
            lblNextHandCards.Name = "lblNextHandCards";
            lblNextHandCards.Size = new Size(120, 15);
            lblNextHandCards.TabIndex = 12;
            lblNextHandCards.Text = "Próxima Mão: -";
            // 
            // Form1
            // 
            ClientSize = new Size(580, 280);
            Controls.Add(lblNextHandCards);
            Controls.Add(lblCurrentHandCards);
            Controls.Add(lblAddedHands);
            Controls.Add(lblTotalHands);
            Controls.Add(lblTableName);
            Controls.Add(btnAddHand);
            Controls.Add(btnStart);
            Controls.Add(btnRestart);
            Controls.Add(txtOutputPath);
            Controls.Add(btnSelectOutput);
            Controls.Add(txtHHPath);
            Controls.Add(btnSelectHH);
            Name = "Form1";
            Text = "Hand History Feeder";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Button btnSelectHH;
        private System.Windows.Forms.TextBox txtHHPath;
        private System.Windows.Forms.Button btnSelectOutput;
        private System.Windows.Forms.TextBox txtOutputPath;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnAddHand;
        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.Label lblTotalHands;
        private System.Windows.Forms.Label lblCurrentHand;
        private System.Windows.Forms.Label lblAddedHands;
        private System.Windows.Forms.Label lblNextHandCards;
        private System.Windows.Forms.Label lblCurrentHandCards;
    }
}
