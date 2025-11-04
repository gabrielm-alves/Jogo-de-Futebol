namespace JogoDeFutebolWPF.Classes
{
    public class Atacante
    {
        public string Nome { get; set; }
        public int Numero { get; set; }
        public Chuteira Chuteira { get; set; }

        public Atacante(string nome, int numero, Chuteira chuteira)
        {
            Nome = nome;
            Numero = numero;
            Chuteira = chuteira;
        }

        public string Chutar(Bola bola)
        {
            return $"{Nome} chutou a bola {bola.Marca} com a chuteira {Chuteira.Modelo}.";
        }
    }
}
