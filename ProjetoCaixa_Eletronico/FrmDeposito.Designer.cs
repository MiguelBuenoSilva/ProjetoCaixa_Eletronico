namespace ProjetoCaixa_Eletronico
{
    partial class FrmDeposito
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDeposito));
            BtnVoltar = new Button();
            BtnConfirmarDeposito = new Button();
            TxtDepositarValor = new TextBox();
            LblDeposito = new Label();
            PainelSaque = new Panel();
            LblTelaDeposito = new Label();
            PainelSaque.SuspendLayout();
            SuspendLayout();
            // 
            // BtnVoltar
            // 
            BtnVoltar.Location = new Point(36, 296);
            BtnVoltar.Name = "BtnVoltar";
            BtnVoltar.Size = new Size(155, 58);
            BtnVoltar.TabIndex = 10;
            BtnVoltar.Text = "Voltar";
            BtnVoltar.UseVisualStyleBackColor = true;
            BtnVoltar.Click += BtnVoltar_Click;
            // 
            // BtnConfirmarDeposito
            // 
            BtnConfirmarDeposito.Location = new Point(293, 296);
            BtnConfirmarDeposito.Name = "BtnConfirmarDeposito";
            BtnConfirmarDeposito.Size = new Size(167, 58);
            BtnConfirmarDeposito.TabIndex = 9;
            BtnConfirmarDeposito.Text = "Confirmar Deposito";
            BtnConfirmarDeposito.UseVisualStyleBackColor = true;
            BtnConfirmarDeposito.Click += BtnConfirmarDeposito_Click;
            // 
            // TxtDepositarValor
            // 
            TxtDepositarValor.Location = new Point(238, 214);
            TxtDepositarValor.Name = "TxtDepositarValor";
            TxtDepositarValor.Size = new Size(237, 23);
            TxtDepositarValor.TabIndex = 8;
            TxtDepositarValor.KeyPress += TxtDepositarValor_KeyPress;
            // 
            // LblDeposito
            // 
            LblDeposito.AutoSize = true;
            LblDeposito.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDeposito.Location = new Point(13, 212);
            LblDeposito.Name = "LblDeposito";
            LblDeposito.Size = new Size(219, 21);
            LblDeposito.TabIndex = 7;
            LblDeposito.Text = "Digite o valor do depositar:";
            // 
            // PainelSaque
            // 
            PainelSaque.BackColor = Color.Navy;
            PainelSaque.Controls.Add(LblTelaDeposito);
            PainelSaque.Location = new Point(0, 1);
            PainelSaque.Name = "PainelSaque";
            PainelSaque.Size = new Size(561, 61);
            PainelSaque.TabIndex = 6;
            // 
            // LblTelaDeposito
            // 
            LblTelaDeposito.AutoSize = true;
            LblTelaDeposito.BackColor = Color.Transparent;
            LblTelaDeposito.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTelaDeposito.ForeColor = Color.White;
            LblTelaDeposito.Location = new Point(3, 10);
            LblTelaDeposito.Name = "LblTelaDeposito";
            LblTelaDeposito.Size = new Size(256, 40);
            LblTelaDeposito.TabIndex = 0;
            LblTelaDeposito.Text = "Realizar Deposito";
            // 
            // FrmDeposito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 450);
            Controls.Add(BtnVoltar);
            Controls.Add(BtnConfirmarDeposito);
            Controls.Add(TxtDepositarValor);
            Controls.Add(LblDeposito);
            Controls.Add(PainelSaque);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmDeposito";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmDeposito";
            PainelSaque.ResumeLayout(false);
            PainelSaque.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnVoltar;
        private Button BtnConfirmarDeposito;
        private TextBox TxtDepositarValor;
        private Label LblDeposito;
        private Panel PainelSaque;
        private Label LblTelaDeposito;
    }
}