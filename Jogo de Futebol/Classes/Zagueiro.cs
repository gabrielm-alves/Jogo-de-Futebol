namespace JogoDeFutebolWPF.Classes
{
    public class Zagueiro
    {
        public string Nome { get; set; }
        public int Numero { get; set; }
        public Chuteira Chuteira { get; set; }

        public Zagueiro(string nome, int numero, Chuteira chuteira)
        {
            Nome = nome;
            Numero = numero;
            Chuteira = chuteira;
        }

        public string Desarmar()
        {
            return $"{Nome} fez um desarme preciso!";
        }
    }
}
