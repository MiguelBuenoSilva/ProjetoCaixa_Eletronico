namespace ProjetoCaixa_Eletronico
{
    partial class FrmExtrato
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmExtrato));
            panel1 = new Panel();
            label1 = new Label();
            BtnVoltar = new Button();
            LstExtrato = new ListBox();
            LblSaldoAtual = new Label();
            LblQtdDepositos = new Label();
            LblQtdSaques = new Label();
            LblQtdConsultas = new Label();
            LblDepositos = new Label();
            LblSaques = new Label();
            LblConsultas = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(733, 72);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(196, 9);
            label1.Name = "label1";
            label1.Size = new Size(293, 47);
            label1.TabIndex = 0;
            label1.Text = "Extrato Bancário";
            // 
            // BtnVoltar
            // 
            BtnVoltar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVoltar.Location = new Point(12, 442);
            BtnVoltar.Name = "BtnVoltar";
            BtnVoltar.Size = new Size(105, 45);
            BtnVoltar.TabIndex = 7;
            BtnVoltar.Text = "Voltar\r\n";
            BtnVoltar.UseVisualStyleBackColor = true;
            BtnVoltar.Click += BtnVoltar_Click;
            // 
            // LstExtrato
            // 
            LstExtrato.FormattingEnabled = true;
            LstExtrato.ItemHeight = 15;
            LstExtrato.Location = new Point(12, 104);
            LstExtrato.Name = "LstExtrato";
            LstExtrato.Size = new Size(608, 229);
            LstExtrato.TabIndex = 8;
            // 
            // LblSaldoAtual
            // 
            LblSaldoAtual.AutoSize = true;
            LblSaldoAtual.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSaldoAtual.Location = new Point(12, 336);
            LblSaldoAtual.Name = "LblSaldoAtual";
            LblSaldoAtual.Size = new Size(213, 30);
            LblSaldoAtual.TabIndex = 9;
            LblSaldoAtual.Text = "Saldo Atual: R$ 0,00";
            // 
            // LblQtdDepositos
            // 
            LblQtdDepositos.AutoSize = true;
            LblQtdDepositos.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblQtdDepositos.Location = new Point(299, 352);
            LblQtdDepositos.Name = "LblQtdDepositos";
            LblQtdDepositos.Size = new Size(38, 45);
            LblQtdDepositos.TabIndex = 10;
            LblQtdDepositos.Text = "0\r\n";
            // 
            // LblQtdSaques
            // 
            LblQtdSaques.AutoSize = true;
            LblQtdSaques.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblQtdSaques.Location = new Point(425, 352);
            LblQtdSaques.Name = "LblQtdSaques";
            LblQtdSaques.Size = new Size(38, 45);
            LblQtdSaques.TabIndex = 11;
            LblQtdSaques.Text = "0";
            // 
            // LblQtdConsultas
            // 
            LblQtdConsultas.AutoSize = true;
            LblQtdConsultas.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblQtdConsultas.Location = new Point(582, 352);
            LblQtdConsultas.Name = "LblQtdConsultas";
            LblQtdConsultas.Size = new Size(38, 45);
            LblQtdConsultas.TabIndex = 12;
            LblQtdConsultas.Text = "0";
            // 
            // LblDepositos
            // 
            LblDepositos.AutoSize = true;
            LblDepositos.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDepositos.Location = new Point(275, 418);
            LblDepositos.Name = "LblDepositos";
            LblDepositos.Size = new Size(95, 25);
            LblDepositos.TabIndex = 13;
            LblDepositos.Text = "Depositos";
            // 
            // LblSaques
            // 
            LblSaques.AutoSize = true;
            LblSaques.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblSaques.Location = new Point(407, 418);
            LblSaques.Name = "LblSaques";
            LblSaques.Size = new Size(72, 25);
            LblSaques.TabIndex = 14;
            LblSaques.Text = "Saques";
            // 
            // LblConsultas
            // 
            LblConsultas.AutoSize = true;
            LblConsultas.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblConsultas.Location = new Point(517, 418);
            LblConsultas.Name = "LblConsultas";
            LblConsultas.Size = new Size(164, 25);
            LblConsultas.TabIndex = 15;
            LblConsultas.Text = "Consulta de Saldo";
            // 
            // FrmExtrato
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 499);
            Controls.Add(LblConsultas);
            Controls.Add(LblSaques);
            Controls.Add(LblDepositos);
            Controls.Add(LblQtdConsultas);
            Controls.Add(LblQtdSaques);
            Controls.Add(LblQtdDepositos);
            Controls.Add(LblSaldoAtual);
            Controls.Add(LstExtrato);
            Controls.Add(BtnVoltar);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmExtrato";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmExtrato";
            Load += FrmExtrato_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button BtnVoltar;
        private ListBox LstExtrato;
        private Label LblSaldoAtual;
        private Label LblQtdDepositos;
        private Label LblQtdSaques;
        private Label LblQtdConsultas;
        private Label LblDepositos;
        private Label LblSaques;
        private Label LblConsultas;
    }
}