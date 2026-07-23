using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoCaixa_Eletronico
{
    internal class DadosDaConta
    {
        // Regras de Negócio e Dados do Usuário Único
        public const string NomeSistema = "Caixa Pro";
        public const string SenhaCorreta = "1234"; // Senha fixa definida no código
        public const string Titular = "Miguel";
        public static decimal Saldo { get; set; } = 1000.00m; // Saldo inicial de exemplo

        // Histórico de Operações (Extrato)
        public static List<string> Extrato { get; private set; } = new List<string>();

        // Estatísticas do Sistema
        public static int QtdDepositos { get; set; } = 0;
        public static int QtdSaques { get; set; } = 0;
        public static int QtdConsultas { get; set; } = 0;
        public static int TotalOperacoes { get; set; } = 0;

        // Métodos de Controle
        public static void RegistrarOperacao(string descricao)
        {
            string dataHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            // Adiciona a string formatada na List estática
            Extrato.Add($"{dataHora} - {descricao}");
            TotalOperacoes++;
        }

        public static void ResetarSessao()
        {
            Saldo = 1000.00m;
            Extrato.Clear();
            QtdDepositos = 0;
            QtdSaques = 0;
            TotalOperacoes = 0;
        }
    }
}

