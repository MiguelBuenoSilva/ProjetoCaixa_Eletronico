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
    public partial class FrmConsultarSaldo : Form
    {
        public FrmConsultarSaldo()
        {
            InitializeComponent();
            
            ExibirSaldoAtual();
            DadosDaConta.QtdConsultas++;

            DadosDaConta.RegistrarOperacao($"Consulta de Saldo realizada: Saldo de {DadosDaConta.Saldo:C2}");
        }

        // AQUI: O método fica declarado dentro da própria classe da tela
        private void ExibirSaldoAtual()
        {
            LblValorSaldo.Text = $"{DadosDaConta.Saldo:C2}";
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
