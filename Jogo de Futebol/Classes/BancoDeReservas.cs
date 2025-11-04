using System.Collections.Generic;
using System.Text;

namespace JogoDeFutebolWPF.Classes
{
    public class BancoDeReservas
    {
        private List<string> reservas = new List<string>();

        public void AdicionarReserva(string nome)
        {
            reservas.Add(nome);
        }

        public string ListarReservas()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Reservas disponíveis:");
            foreach (var r in reservas)
                sb.AppendLine($" - {r}");
            return sb.ToString();
        }
    }
}
