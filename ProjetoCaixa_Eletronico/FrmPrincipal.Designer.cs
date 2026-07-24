namespace ProjetoCaixa_Eletronico
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            BtnSacar = new Button();
            BtnConsultar = new Button();
            BtnDepositar = new Button();
            BtnExtrato = new Button();
            BtnEncerrar = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSacar
            // 
            BtnSacar.Location = new Point(432, 309);
            BtnSacar.Name = "BtnSacar";
            BtnSacar.Size = new Size(209, 92);
            BtnSacar.TabIndex = 0;
            BtnSacar.Text = "Saque";
            BtnSacar.UseVisualStyleBackColor = true;
            BtnSacar.Click += BtnSacar_Click;
            // 
            // BtnConsultar
            // 
            BtnConsultar.Location = new Point(12, 94);
            BtnConsultar.Name = "BtnConsultar";
            BtnConsultar.Size = new Size(209, 93);
            BtnConsultar.TabIndex = 1;
            BtnConsultar.Text = "Consultar Saldo";
            BtnConsultar.UseVisualStyleBackColor = true;
            BtnConsultar.Click += BtnConsultar_Click;
            // 
            // BtnDepositar
            // 
            BtnDepositar.Location = new Point(12, 308);
            BtnDepositar.Name = "BtnDepositar";
            BtnDepositar.Size = new Size(209, 93);
            BtnDepositar.TabIndex = 2;
            BtnDepositar.Text = "Deposíto";
            BtnDepositar.UseVisualStyleBackColor = true;
            BtnDepositar.Click += BtnDepositar_Click;
            // 
            // BtnExtrato
            // 
            BtnExtrato.Location = new Point(432, 94);
            BtnExtrato.Name = "BtnExtrato";
            BtnExtrato.Size = new Size(209, 93);
            BtnExtrato.TabIndex = 3;
            BtnExtrato.Text = "Extrato da Conta";
            BtnExtrato.UseVisualStyleBackColor = true;
            BtnExtrato.Click += BtnExtrato_Click;
            // 
            // BtnEncerrar
            // 
            BtnEncerrar.Location = new Point(230, 466);
            BtnEncerrar.Name = "BtnEncerrar";
            BtnEncerrar.Size = new Size(177, 65);
            BtnEncerrar.TabIndex = 4;
            BtnEncerrar.Text = "Encerrar";
            BtnEncerrar.UseVisualStyleBackColor = true;
            BtnEncerrar.Click += BtnEncerrar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(722, 72);
            panel1.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 7);
            label1.Name = "label1";
            label1.Size = new Size(262, 40);
            label1.TabIndex = 0;
            label1.Text = "Seja Bem-Vindo !!";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 553);
            Controls.Add(panel1);
            Controls.Add(BtnEncerrar);
            Controls.Add(BtnExtrato);
            Controls.Add(BtnDepositar);
            Controls.Add(BtnConsultar);
            Controls.Add(BtnSacar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPrincipal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button BtnSacar;
        private Button BtnConsultar;
        private Button BtnDepositar;
        private Button BtnExtrato;
        private Button BtnEncerrar;
        private Panel panel1;
        private Label label1;
    }
}