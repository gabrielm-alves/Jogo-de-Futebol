namespace JogoDeFutebolWPF.Classes
{
    public class Goleiro
    {
        public string Nome { get; set; }
        public int Numero { get; set; }
        public Chuteira Chuteira { get; set; }

        public Goleiro(string nome, int numero, Chuteira chuteira)
        {
            Nome = nome;
            Numero = numero;
            Chuteira = chuteira;
        }

        public string Defender(Trave trave)
        {
            return $"{Nome} defendeu uma bola na trave do lado {trave.Lado}!";
        }
    }
}
