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
    public partial class FrmExtrato : Form
    {
        public FrmExtrato()
        {
            InitializeComponent();
            this.Text = DadosDaConta.NomeSistema + " - Extrato Bancário";
        }
        private void CarregarExtrato()
        {
            // Limpa os itens antigos do ListBox
            LstExtrato.Items.Clear();

            LblQtdDepositos.Text = DadosDaConta.QtdDepositos.ToString();
            LblQtdSaques.Text = DadosDaConta.QtdSaques.ToString();
            LblQtdConsultas.Text = DadosDaConta.QtdConsultas.ToString();

            if (DadosDaConta.Extrato == null || DadosDaConta.Extrato.Count == 0)
            {
                LstExtrato.Items.Add("Nenhuma movimentação realizada nesta sessão." );
                LblSaldoAtual.Text = $"Saldo Atual: {DadosDaConta.Saldo:C2}";
                return;
            }

            // Adiciona cada registro do histórico diretamente no ListBox
            foreach (var operacao in DadosDaConta.Extrato)
            {
                LstExtrato.Items.Add(operacao);
            }

            // Atualiza o saldo atual exibido na tela
            LblSaldoAtual.Text = $"Saldo Atual: {DadosDaConta.Saldo:C2}";
        }

        private void FrmExtrato_Load(object sender, EventArgs e)
        {
            CarregarExtrato();
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
    }
}
