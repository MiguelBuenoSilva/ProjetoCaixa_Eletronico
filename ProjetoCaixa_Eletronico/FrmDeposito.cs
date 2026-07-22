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
            if (!decimal.TryParse(TxtDepositarValor.Text, out decimal valorDeposito))
            {
                MessageBox.Show("Por favor, digite um valor numérico válido.",
                                DadosDaConta.NomeSistema,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                TxtDepositarValor.Clear();
                TxtDepositarValor.Focus();
                return;
            }

            if (valorDeposito <= 0)
            {
                MessageBox.Show("Informe um valor maior que R$ 0,00 para depósito.",
                                DadosDaConta.NomeSistema,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                TxtDepositarValor.Focus();
                return;
            }

            // Atualiza o saldo global e registra a operação
            DadosDaConta.Saldo += valorDeposito;
            DadosDaConta.RegistrarOperacao($"Depósito realizado: +{valorDeposito:C2}");

            MessageBox.Show($"Depósito de {valorDeposito:C2} realizado com sucesso!",
                            DadosDaConta.NomeSistema,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            this.Close();
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }

}

