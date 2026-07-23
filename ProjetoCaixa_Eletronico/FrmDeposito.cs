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
            this.AcceptButton = BtnConfirmarDeposito;
        }

        private void BtnConfirmarDeposito_Click(object sender, EventArgs e)
        {
            Depositar();

        }


        // Método responsável por processar o depósito
        private void Depositar()
        {

            string textoDigitado = TxtDepositarValor.Text.Replace('.', ',');

            if (!decimal.TryParse(textoDigitado, out decimal valorDeposito) || valorDeposito < 0.01m)
            {
                MessageBox.Show("Informe um valor de depósito válido a partir de R$ 0,01.", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtDepositarValor.Clear();
                TxtDepositarValor.Focus();
                return;
            }

            valorDeposito = Math.Round(valorDeposito, 2);
            using (FrmConfirmarSenha telaValidacao = new FrmConfirmarSenha())
            {
                if (telaValidacao.ShowDialog(this) == DialogResult.OK)
                {
                    DadosDaConta.Saldo += valorDeposito;
                    DadosDaConta.QtdDepositos++;
                    DadosDaConta.RegistrarOperacao($"Depósito realizado: +{valorDeposito:C2}");

                    MessageBox.Show($"Depósito de {valorDeposito:C2} realizado com sucesso!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Information);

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

