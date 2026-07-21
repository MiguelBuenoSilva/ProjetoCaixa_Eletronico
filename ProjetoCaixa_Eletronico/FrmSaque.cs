using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace ProjetoCaixa_Eletronico
{
    public partial class FrmSaque : Form
    {
        private FrmPrincipal principal;
        public FrmSaque(FrmPrincipal formPrincipal)
        {
            InitializeComponent();
            principal = formPrincipal;
            this.Text = DadosDaConta.NomeSistema + " - Saque";
        }

            private void btnConfirmarSaque_Click(object sender, EventArgs e)
        {
            // 1. Tenta converter o valor digitado
            if (decimal.TryParse(TxtSacarValor.Text, out decimal valor) && valor > 0)
            {
                // 2. Valida se o usuário tem saldo suficiente
                if (valor <= DadosDaConta.Saldo)
                {
                    // Subtrai apenas na memória
                    DadosDaConta.Saldo -= valor;
                    DadosDaConta.RegistrarOperacao($"Saque: -{valor:C2}");

                    MessageBox.Show("Saque realizado com sucesso!", DadosDaConta.NomeSistema);
                    this.Close(); // Fecha a tela e volta para a principal
                }
                else
                {
                    MessageBox.Show("Saldo insuficiente para esta operação!", DadosDaConta.NomeSistema);
                }
            }
            else
            {
                MessageBox.Show("Por favor, informe um valor válido.", DadosDaConta.NomeSistema);
            }
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

