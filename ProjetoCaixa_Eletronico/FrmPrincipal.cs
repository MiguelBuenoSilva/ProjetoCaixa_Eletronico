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

        // Eventos de clique dos botões:
        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            TrocarTela("Consultar");
        }

        private void BtnSacar_Click(object sender, EventArgs e)
        {
            TrocarTela("Saque");
        }

        private void BtnDepositar_Click(object sender, EventArgs e)
        {
            TrocarTela("Deposito");
        }

        private void BtnExtrato_Click(object sender, EventArgs e)
        {
            TrocarTela("Extrato");
        }

        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            TrocarTela("Sair");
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

                case "Saque":
                    FrmSaque telaSaque = new FrmSaque(this);
                    telaSaque.ShowDialog();
                    break;

                case "Deposito":
                    FrmDeposito telaDeposito = new FrmDeposito(this); // Corrigido de FormDeposito para FrmDeposito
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

        
    }
}
