namespace ProjetoCaixa_Eletronico
{
    public partial class FrmTelaLogin : Form
    {
        private int tentativasRestantes = 3;
        public FrmTelaLogin()
        {
            InitializeComponent();
            this.Text = DadosDaConta.NomeSistema + " - Login";
            LblMensagem.Text = $"Tentativas restantes: {tentativasRestantes}";
        }

            private void ValidarLogin()
        {
            string senhaDigitada = TxtSenha.Text;

            if (string.IsNullOrWhiteSpace(senhaDigitada))
            {
                ExibirMensagem("Por favor, digite a senha.", DadosDaConta.NomeSistema);
                return;
            }

            if (senhaDigitada == DadosDaConta.SenhaCorreta)
            {
                ExibirMensagem("Acesso liberado! Bem-vindo ao Caixa Pro.", DadosDaConta.NomeSistema);

                // Abre a Tela Principal e esconde a tela de login
                FrmPrincipal principal = new FrmPrincipal(this);
                principal.Show();
                this.Hide();

                // Reseta as tentativas para quando o usuário deslogar
                tentativasRestantes = 3;
                LblMensagem.Text = $"Tentativas restantes: {tentativasRestantes}";
                TxtSenha.Clear();
            }
            else
            {
                tentativasRestantes--;

                if (tentativasRestantes <= 0)
                {
                    LblMensagem.Text = "Acesso bloqueado!";
                    TxtSenha.Enabled = false;
                    BtnEntrar.Enabled = false;
                    ExibirMensagem("Número de tentativas excedido. Sistema bloqueado!", DadosDaConta.NomeSistema);
                }
                else
                {
                    LblMensagem.Text = $"Senha incorreta! Tentativas restantes: {tentativasRestantes}";
                    TxtSenha.Clear();
                    TxtSenha.Focus();
                }
            }
        }
        // Bloqueia a digitação de letras no campo de senha
        private void txtSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Método: ExibirMensagem()
        private void ExibirMensagem(string mensagem, string titulo)
        {
            MessageBox.Show(mensagem, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

