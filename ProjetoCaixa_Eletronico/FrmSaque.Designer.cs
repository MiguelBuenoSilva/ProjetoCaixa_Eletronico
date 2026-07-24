namespace ProjetoCaixa_Eletronico
{
    partial class FrmSaque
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSaque));
            PainelSaque = new Panel();
            LblTelaSaque = new Label();
            LblSaque = new Label();
            TxtSacarValor = new TextBox();
            BtnConfirmarSaque = new Button();
            BtnVoltar = new Button();
            PainelSaque.SuspendLayout();
            SuspendLayout();
            // 
            // PainelSaque
            // 
            PainelSaque.BackColor = Color.Navy;
            PainelSaque.Controls.Add(LblTelaSaque);
            PainelSaque.Location = new Point(0, -1);
            PainelSaque.Name = "PainelSaque";
            PainelSaque.Size = new Size(558, 60);
            PainelSaque.TabIndex = 0;
            // 
            // LblTelaSaque
            // 
            LblTelaSaque.AutoSize = true;
            LblTelaSaque.BackColor = Color.Transparent;
            LblTelaSaque.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTelaSaque.ForeColor = Color.White;
            LblTelaSaque.Location = new Point(3, 10);
            LblTelaSaque.Name = "LblTelaSaque";
            LblTelaSaque.Size = new Size(217, 40);
            LblTelaSaque.TabIndex = 0;
            LblTelaSaque.Text = "Realizar Saque";
            // 
            // LblSaque
            // 
            LblSaque.AutoSize = true;
            LblSaque.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSaque.Location = new Point(12, 209);
            LblSaque.Name = "LblSaque";
            LblSaque.Size = new Size(248, 21);
            LblSaque.TabIndex = 1;
            LblSaque.Text = "Digite o valor que deseja sacar:";
            // 
            // TxtSacarValor
            // 
            TxtSacarValor.Location = new Point(277, 209);
            TxtSacarValor.Name = "TxtSacarValor";
            TxtSacarValor.Size = new Size(175, 23);
            TxtSacarValor.TabIndex = 2;
            TxtSacarValor.KeyPress += TxtSacarValor_KeyPress_1;
            // 
            // BtnConfirmarSaque
            // 
            BtnConfirmarSaque.Location = new Point(277, 285);
            BtnConfirmarSaque.Name = "BtnConfirmarSaque";
            BtnConfirmarSaque.Size = new Size(163, 54);
            BtnConfirmarSaque.TabIndex = 4;
            BtnConfirmarSaque.Text = "Confirmar Saque";
            BtnConfirmarSaque.UseVisualStyleBackColor = true;
            BtnConfirmarSaque.Click += BtnConfirmarSaque_Click_1;
            // 
            // BtnVoltar
            // 
            BtnVoltar.Location = new Point(53, 290);
            BtnVoltar.Name = "BtnVoltar";
            BtnVoltar.Size = new Size(138, 49);
            BtnVoltar.TabIndex = 5;
            BtnVoltar.Text = "Voltar";
            BtnVoltar.UseVisualStyleBackColor = true;
            BtnVoltar.Click += BtnVoltar_Click;
            // 
            // FrmSaque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(558, 482);
            Controls.Add(BtnVoltar);
            Controls.Add(BtnConfirmarSaque);
            Controls.Add(TxtSacarValor);
            Controls.Add(LblSaque);
            Controls.Add(PainelSaque);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmSaque";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmSaque";
            PainelSaque.ResumeLayout(false);
            PainelSaque.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel PainelSaque;
        private Label LblTelaSaque;
        private Label LblSaque;
        private TextBox TxtSacarValor;
        private Button BtnConfirmarSaque;
        private Button BtnVoltar;
    }
}