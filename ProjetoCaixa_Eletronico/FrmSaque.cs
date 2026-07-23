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
        decimal valorSaque;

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

           

            MessageBox.Show("Saque realizado com sucesso!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 3. Pede a confirmação da senha
            using (FrmConfirmarSenha telaValidacao = new FrmConfirmarSenha())
            {
                // Só entra aqui se a senha for digitada corretamente
                if (telaValidacao.ShowDialog(this) == DialogResult.OK)
                {
                    // 4. Efetiva o saque uma única vez
                    DadosDaConta.Saldo -= valorSaque;
                    DadosDaConta.QtdSaques++;
                    DadosDaConta.RegistrarOperacao($"Saque realizado: -{valorSaque:C2}");

                    MessageBox.Show($"Saque de {valorSaque:C2} realizado com sucesso!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();

                }
            }
        }



        private void TxtSacarValor_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // Bloqueia se não for número, Backspace ou vírgula
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Impede a digitação de uma segunda vírgula
            if (e.KeyChar == ',' && TxtSacarValor.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

    }
}

