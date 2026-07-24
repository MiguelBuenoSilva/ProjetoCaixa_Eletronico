namespace ProjetoCaixa_Eletronico
{
    partial class FrmConsultarSaldo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsultarSaldo));
            LblValorSaldo = new Label();
            PainelSaque = new Panel();
            LblTelaConsulta = new Label();
            BtnVoltar = new Button();
            PainelSaque.SuspendLayout();
            SuspendLayout();
            // 
            // LblValorSaldo
            // 
            LblValorSaldo.AutoSize = true;
            LblValorSaldo.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblValorSaldo.Location = new Point(119, 223);
            LblValorSaldo.Name = "LblValorSaldo";
            LblValorSaldo.Size = new Size(120, 47);
            LblValorSaldo.TabIndex = 0;
            LblValorSaldo.Text = "label1";
            // 
            // PainelSaque
            // 
            PainelSaque.BackColor = Color.Navy;
            PainelSaque.Controls.Add(LblTelaConsulta);
            PainelSaque.Location = new Point(3, 0);
            PainelSaque.Name = "PainelSaque";
            PainelSaque.Size = new Size(476, 60);
            PainelSaque.TabIndex = 1;
            // 
            // LblTelaConsulta
            // 
            LblTelaConsulta.AutoSize = true;
            LblTelaConsulta.BackColor = Color.Transparent;
            LblTelaConsulta.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTelaConsulta.ForeColor = Color.White;
            LblTelaConsulta.Location = new Point(3, 9);
            LblTelaConsulta.Name = "LblTelaConsulta";
            LblTelaConsulta.Size = new Size(233, 40);
            LblTelaConsulta.TabIndex = 0;
            LblTelaConsulta.Text = "Consultar Saldo";
            // 
            // BtnVoltar
            // 
            BtnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVoltar.Location = new Point(146, 370);
            BtnVoltar.Name = "BtnVoltar";
            BtnVoltar.Size = new Size(163, 61);
            BtnVoltar.TabIndex = 2;
            BtnVoltar.Text = "Voltar";
            BtnVoltar.UseVisualStyleBackColor = true;
            BtnVoltar.Click += BtnVoltar_Click;
            // 
            // FrmConsultarSaldo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 488);
            Controls.Add(BtnVoltar);
            Controls.Add(PainelSaque);
            Controls.Add(LblValorSaldo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmConsultarSaldo";
            Text = "FrmConsultarSaldo";
            PainelSaque.ResumeLayout(false);
            PainelSaque.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblValorSaldo;
        private Panel PainelSaque;
        private Label LblTelaConsulta;
        private Button BtnVoltar;
    }
}