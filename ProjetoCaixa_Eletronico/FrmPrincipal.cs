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
    public partial class FrmPrincipal : Form
    {
        private FrmTelaLogin formLoginOriginal;
        public FrmPrincipal(FrmTelaLogin loginForm)
        {
            InitializeComponent();
            formLoginOriginal = loginForm;
            this.Text = DadosDaConta.NomeSistema + " - Menu Principal";
           
        }

        // Método centralizador que usa o Switch Case para navegar entre as telas
        private void TrocarTela(string acao)
        {
            switch (acao)
            {
                case "Consultar":
                    FrmConsultarSaldo telaConsulta = new FrmConsultarSaldo();
                    telaConsulta.ShowDialog();
                    break;

                case "Saca":
                    FrmSaque telaSaque = new FrmSaque(this);
                    telaSaque.ShowDialog();
                    break;

                case "Deposito":
                    FormDeposito telaDeposito = new FrmDeposito(this);
                    telaDeposito.ShowDialog();
                    break;

                case "Extrato":
                    FrmExtrato telaExtrato = new FrmExtrato();
                    telaExtrato.ShowDialog();
                    break;

                case "Sair":
                    DadosDaConta.ResetarSessao();
                    formLoginOriginal.Show();
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Opção inválida!", DadosDaConta.NomeSistema);
                    break;
            }
        }

        // Eventos de clique dos botões:

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            TrocarTela("Consultar");
        }

        private void btnSacar_Click(object sender, EventArgs e)
        {
            TrocarTela("Saque");
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            TrocarTela("Deposito");
        }

        private void btnExtrato_Click(object sender, EventArgs e)
        {
            TrocarTela("Extrato");
        }

        private void btnEncerrarSessao_Click(object sender, EventArgs e)
        {
            TrocarTela("Sair");
        }
    }
}
