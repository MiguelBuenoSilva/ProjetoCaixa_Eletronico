using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoCaixa_Eletronico
{
    public partial class FrmConfirmarSenha : Form
    {
        public FrmConfirmarSenha()
        {
            InitializeComponent();
            this.AcceptButton = BtnConfirmar;

        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            // Valida se a senha digitada bate com a salva no DadosDaConta
            if (TxtSenha.Text == DadosDaConta.SenhaCorreta)
            {
                this.DialogResult = DialogResult.OK; // Libera para fazer o saque/depósito
                this.Close();
            }
            else
            {
                MessageBox.Show("Senha incorreta! Tente novamente.", "Erro de Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtSenha.Clear();
                TxtSenha.Focus();
            }
        }

        private void FrmConfirmarSenha_Shown(object sender, EventArgs e)
        {
            TxtSenha.Focus();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
