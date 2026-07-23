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
    public partial class FrmDeposito : Form
    {
        decimal valor;
        private FrmPrincipal frmPrincipal;

        public FrmDeposito(FrmPrincipal principal)
        {
            InitializeComponent();
            this.frmPrincipal = principal;
            this.Text = DadosDaConta.NomeSistema + " - Depósito";
        }

        private void BtnConfirmarDeposito_Click(object sender, EventArgs e)
        {
            Depositar();
           
        }


        // Método responsável por processar o depósito
        private void Depositar()
        {
            if (!decimal.TryParse(TxtDepositarValor.Text, out decimal valorDeposito) || valorDeposito <= 0)
            {
                MessageBox.Show("Informe um valor maior que zero para o depósito.",
                                DadosDaConta.NomeSistema,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                TxtDepositarValor.Clear();
                TxtDepositarValor.Focus();
                return; // Interrompe se o valor for inválido
            }

            // 2. Abre a tela de confirmação de senha PASSANDO 'this' PARA FICAR POR CIMA DA TELA DE DEPÓSITO
            using (FrmConfirmarSenha telaValidacao = new FrmConfirmarSenha())
            {
                // O (this) força a janela de senha a abrir em cima do FrmDeposito
                if (telaValidacao.ShowDialog(this) == DialogResult.OK)
                {
                    // 3. Se a senha deu certo, efetiva o depósito e atualiza os dados
                    DadosDaConta.Saldo += valorDeposito;
                    DadosDaConta.QtdDepositos++;
                    DadosDaConta.RegistrarOperacao($"Depósito realizado: +{valorDeposito:C2}");

                    MessageBox.Show($"Depósito de {valorDeposito:C2} realizado com sucesso!",
                                    DadosDaConta.NomeSistema,
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // 4. Só fecha a tela de depósito AGORA, depois que deu tudo certo!
                    this.Close();
                }



            }
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtDepositarValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Impede a digitação de uma segunda vírgula
            if (e.KeyChar == ',' && TxtDepositarValor.Text.Contains(","))
            {
                e.Handled = true;
            }
        }


    }

}

