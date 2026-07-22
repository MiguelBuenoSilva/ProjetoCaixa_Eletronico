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

        private void BtnConfirmarSaque_Click_1(object sender, EventArgs e)
        {
            Sacar();
        }
        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Sacar()
        {
            // 1. Valida o formato e se é maior que zero
            if (!decimal.TryParse(TxtSacarValor.Text, out decimal valor) || valor <= 0)
            {
                MessageBox.Show("Por favor, informe um valor válido.", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtSacarValor.Clear();
                TxtSacarValor.Focus();
                return; // Para a execução aqui!
            }

            // 2. Valida o saldo
            if (valor > DadosDaConta.Saldo)
            {
                MessageBox.Show("Saldo insuficiente para esta operação!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtSacarValor.Focus();
                return; // Para a execução aqui!
            }

            // 3. Sucesso (Fluxo principal sem nenhum IF em volta)
            DadosDaConta.Saldo -= valor;
            DadosDaConta.RegistrarOperacao($"Saque: -{valor:C2}");

            MessageBox.Show("Saque realizado com sucesso!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        private void TxtSacarValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Se não for número, nem Backspace (para apagar), nem vírgula, ignora a tecla
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
            {
                e.Handled = true; // Cancela a tecla digitada
            }
        }
    }
}

