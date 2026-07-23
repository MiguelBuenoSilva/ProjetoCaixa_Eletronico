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
            this.AcceptButton = BtnEntrar;
        }

        private void ValidarLogin()
        {
            string nomeDigitado = TxtNomeUsuario.Text.Trim(); // Supondo que o TextBox do nome se chame TxtNome
            string senhaDigitada = TxtSenha.Text;

            // 1. Validação de campos vazios
            if (string.IsNullOrWhiteSpace(nomeDigitado))
            {
                ExibirMensagem("Por favor, digite o nome.", DadosDaConta.NomeSistema);
                TxtNomeUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(senhaDigitada))
            {
                ExibirMensagem("Por favor, digite a senha.", DadosDaConta.NomeSistema);
                TxtSenha.Focus();
                return;
            }

            // 2. Validação de Credenciais (Nome e Senha)
            if (nomeDigitado == DadosDaConta.Titular && senhaDigitada == DadosDaConta.SenhaCorreta)
            {
                ExibirMensagem($"Acesso liberado! Bem-vindo(a), {DadosDaConta.Titular}!", DadosDaConta.NomeSistema);

                // Abre a Tela Principal e esconde a tela de login
                FrmPrincipal principal = new FrmPrincipal(this);
                principal.Show();
                this.Hide();

                // Reseta os campos e as tentativas para quando o usuário deslogar
                tentativasRestantes = 3;
                LblMensagem.Text = $"Tentativas restantes: {tentativasRestantes}";
                TxtNomeUsuario.Clear();
                TxtSenha.Clear();
            }
            else
            {
                tentativasRestantes--;

                if (tentativasRestantes <= 0)
                {
                    LblMensagem.Text = "Acesso bloqueado!";
                    TxtNomeUsuario.Enabled = false;
                    TxtSenha.Enabled = false;
                    BtnEntrar.Enabled = false;
                    ExibirMensagem("Número de tentativas excedido. Sistema bloqueado!", DadosDaConta.NomeSistema);
                }
                else
                {
                    LblMensagem.Text = $"Usuário ou senha incorretos! Tentativas restantes: {tentativasRestantes}";
                    TxtSenha.Clear();
                    TxtSenha.Focus();
                }
            }
        }
        // Bloqueia a digitação de letras no campo de senha
        private void TxtSenha_KeyPress_1(object sender, KeyPressEventArgs e)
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

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            ValidarLogin();
        }

        private void TxtSenha_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

