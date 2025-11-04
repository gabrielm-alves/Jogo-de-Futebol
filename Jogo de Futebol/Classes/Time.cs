using System.Collections.Generic;
using System.Text;

namespace JogoDeFutebolWPF.Classes
{
    public class Time
    {
        public string Nome { get; set; }
        public Tecnico Tecnico { get; set; }
        public BancoDeReservas Banco { get; set; }

        private List<string> titulares = new List<string>();

        public Time(string nome, Tecnico tecnico, BancoDeReservas banco)
        {
            Nome = nome;
            Tecnico = tecnico;
            Banco = banco;
        }

        public void AdicionarJogador(object jogador)
        {
            var nomeProp = jogador.GetType().GetProperty("Nome");
            if (nomeProp != null)
            {
                string nomeJogador = nomeProp.GetValue(jogador)?.ToString();
                titulares.Add(nomeJogador);
            }
        }

        public string ExibirTime()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Time: {Nome}");
            sb.AppendLine($"Técnico: {Tecnico.Nome}");
            sb.AppendLine("Titulares:");
            foreach (var j in titulares)
                sb.AppendLine($" - {j}");
            sb.AppendLine();
            sb.AppendLine(Banco.ListarReservas());
            return sb.ToString();
        }
    }
}
