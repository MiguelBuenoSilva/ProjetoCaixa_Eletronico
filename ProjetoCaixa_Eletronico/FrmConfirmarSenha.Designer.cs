namespace ProjetoCaixa_Eletronico
{
    partial class FrmConfirmarSenha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConfirmarSenha));
            PainelSaque = new Panel();
            LblTelaDeposito = new Label();
            BtnConfirmar = new Button();
            BtnCancelar = new Button();
            TxtSenha = new TextBox();
            label1 = new Label();
            PainelSaque.SuspendLayout();
            SuspendLayout();
            // 
            // PainelSaque
            // 
            PainelSaque.BackColor = Color.Navy;
            PainelSaque.Controls.Add(LblTelaDeposito);
            PainelSaque.Location = new Point(2, 1);
            PainelSaque.Name = "PainelSaque";
            PainelSaque.Size = new Size(428, 61);
            PainelSaque.TabIndex = 7;
            // 
            // LblTelaDeposito
            // 
            LblTelaDeposito.AutoSize = true;
            LblTelaDeposito.BackColor = Color.Transparent;
            LblTelaDeposito.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTelaDeposito.ForeColor = Color.White;
            LblTelaDeposito.Location = new Point(31, 8);
            LblTelaDeposito.Name = "LblTelaDeposito";
            LblTelaDeposito.Size = new Size(342, 40);
            LblTelaDeposito.TabIndex = 0;
            LblTelaDeposito.Text = "Validação de Segurança";
            // 
            // BtnConfirmar
            // 
            BtnConfirmar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnConfirmar.Location = new Point(64, 180);
            BtnConfirmar.Name = "BtnConfirmar";
            BtnConfirmar.Size = new Size(95, 34);
            BtnConfirmar.TabIndex = 8;
            BtnConfirmar.Text = "Confirmar";
            BtnConfirmar.UseVisualStyleBackColor = true;
            BtnConfirmar.Click += BtnConfirmar_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnCancelar.Location = new Point(257, 179);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(102, 34);
            BtnCancelar.TabIndex = 9;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // TxtSenha
            // 
            TxtSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtSenha.Location = new Point(99, 117);
            TxtSenha.Name = "TxtSenha";
            TxtSenha.Size = new Size(188, 29);
            TxtSenha.TabIndex = 10;
            TxtSenha.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 81);
            label1.Name = "label1";
            label1.Size = new Size(345, 21);
            label1.TabIndex = 11;
            label1.Text = "Digite sua senha para confirmar a operação:";
            // 
            // FrmConfirmarSenha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 247);
            Controls.Add(label1);
            Controls.Add(TxtSenha);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnConfirmar);
            Controls.Add(PainelSaque);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmConfirmarSenha";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmConfirmarSenha";
            Shown += FrmConfirmarSenha_Shown;
            PainelSaque.ResumeLayout(false);
            PainelSaque.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel PainelSaque;
        private Label LblTelaDeposito;
        private Button BtnConfirmar;
        private Button BtnCancelar;
        private TextBox TxtSenha;
        private Label label1;
    }
}