namespace ProjetoCaixa_Eletronico
{
    partial class FrmTelaLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTelaLogin));
            TxtNomeUsuario = new TextBox();
            TxtSenha = new TextBox();
            LblSenha = new Label();
            LblNomeUsuario = new Label();
            BtnEntrar = new Button();
            label1 = new Label();
            LblMensagem = new Label();
            SuspendLayout();
            // 
            // TxtNomeUsuario
            // 
            TxtNomeUsuario.Location = new Point(12, 187);
            TxtNomeUsuario.Name = "TxtNomeUsuario";
            TxtNomeUsuario.Size = new Size(261, 23);
            TxtNomeUsuario.TabIndex = 2;
            // 
            // TxtSenha
            // 
            TxtSenha.Location = new Point(12, 248);
            TxtSenha.Name = "TxtSenha";
            TxtSenha.PasswordChar = '*';
            TxtSenha.Size = new Size(261, 23);
            TxtSenha.TabIndex = 4;
            TxtSenha.TextChanged += TxtSenha_TextChanged;
            TxtSenha.KeyPress += TxtSenha_KeyPress_1;
            // 
            // LblSenha
            // 
            LblSenha.AutoSize = true;
            LblSenha.BackColor = Color.Transparent;
            LblSenha.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSenha.Location = new Point(12, 225);
            LblSenha.Name = "LblSenha";
            LblSenha.Size = new Size(55, 20);
            LblSenha.TabIndex = 3;
            LblSenha.Text = "Senha:";
            // 
            // LblNomeUsuario
            // 
            LblNomeUsuario.AutoSize = true;
            LblNomeUsuario.BackColor = Color.Transparent;
            LblNomeUsuario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNomeUsuario.Location = new Point(12, 164);
            LblNomeUsuario.Name = "LblNomeUsuario";
            LblNomeUsuario.Size = new Size(135, 20);
            LblNomeUsuario.TabIndex = 1;
            LblNomeUsuario.Text = "Nome de Usuário:";
            // 
            // BtnEntrar
            // 
            BtnEntrar.BackColor = Color.Blue;
            BtnEntrar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEntrar.ForeColor = Color.White;
            BtnEntrar.Location = new Point(66, 290);
            BtnEntrar.Name = "BtnEntrar";
            BtnEntrar.Size = new Size(157, 43);
            BtnEntrar.TabIndex = 5;
            BtnEntrar.Text = "Entrar";
            BtnEntrar.UseVisualStyleBackColor = false;
            BtnEntrar.Click += BtnEntrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(71, 104);
            label1.Name = "label1";
            label1.Size = new Size(152, 32);
            label1.TabIndex = 0;
            label1.Text = "Login Conta";
            // 
            // LblMensagem
            // 
            LblMensagem.AutoSize = true;
            LblMensagem.BackColor = Color.Transparent;
            LblMensagem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblMensagem.ForeColor = Color.Red;
            LblMensagem.Location = new Point(207, 272);
            LblMensagem.Name = "LblMensagem";
            LblMensagem.Size = new Size(40, 15);
            LblMensagem.TabIndex = 6;
            LblMensagem.Text = "label2";
            // 
            // FrmTelaLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(948, 556);
            Controls.Add(LblMensagem);
            Controls.Add(BtnEntrar);
            Controls.Add(label1);
            Controls.Add(TxtSenha);
            Controls.Add(LblSenha);
            Controls.Add(LblNomeUsuario);
            Controls.Add(TxtNomeUsuario);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmTelaLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tela de Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox TxtNomeUsuario;
        private Button BtnEntrar;
        private Label LblNomeUsuario;
        private Label LblSenha;
        private TextBox TxtSenha;
        private Label label1;
        private Label LblMensagem;
    }
}
