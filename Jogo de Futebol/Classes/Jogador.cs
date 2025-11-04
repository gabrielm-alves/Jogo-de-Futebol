using JogoDeFutebolWPF.Classes;

namespace JogoDeFutebolWPF.Classes
{
    // Classe base para jogadores
    public abstract class Jogador
    {
        public string Nome { get; set; }
        public int Numero { get; set; }
        public int Stamina { get; set; } = 100;

        // Composição: cada jogador tem uma chuteira
        protected Chuteira chuteira;

        protected Jogador(string nome, int numero)
        {
            Nome = nome;
            Numero = numero;
            chuteira = new Chuteira("Modelo Genérico");
        }

        public abstract string Descrever();

        public string Correr()
        {
            Stamina = (Stamina - 5) < 0 ? 0 : Stamina - 5;
            return $"{Nome} correu. Stamina atual: {Stamina}.";
        }
    }
}
