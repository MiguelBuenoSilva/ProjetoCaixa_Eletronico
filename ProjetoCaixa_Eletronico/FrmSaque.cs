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
            this.AcceptButton = BtnConfirmarSaque;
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
       
        
            // 1. Converte ponto em vírgula para não quebrar a conversão
            string textoDigitado = TxtSacarValor.Text.Replace('.', ',');

            // 2. Valida se é um número válido e se é no mínimo R$ 0,01
            if (!decimal.TryParse(textoDigitado, out valorSaque) || valorSaque < 0.01m)
            {
                MessageBox.Show("Informe um valor válido a partir de R$ 0,01.", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtSacarValor.Clear();
                TxtSacarValor.Focus();
                return;
            }

            // 3. Arredonda para 2 casas decimais (ex: R$ 0,01 ou R$ 10,00)
            valorSaque = Math.Round(valorSaque, 2);

            // 4. Valida se há saldo suficiente
            if (valorSaque > DadosDaConta.Saldo)
            {
                MessageBox.Show("Saldo insuficiente para esta operação!", DadosDaConta.NomeSistema, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtSacarValor.Focus();
                return;
            }

            // 5. Confirmação de senha e execução
            using (FrmConfirmarSenha telaValidacao = new FrmConfirmarSenha())
            {
                if (telaValidacao.ShowDialog(this) == DialogResult.OK)
                {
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
            // Se o usuário digitar ponto, troca para vírgula
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Aceita apenas números, Backspace e vírgula
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Bloqueia se já houver uma vírgula no campo
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ',' && txt.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

    }
}

