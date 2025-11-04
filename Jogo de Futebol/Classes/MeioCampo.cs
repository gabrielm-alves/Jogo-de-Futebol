namespace JogoDeFutebolWPF.Classes
{
    public class MeioCampo
    {
        public string Nome { get; set; }
        public int Numero { get; set; }
        public Chuteira Chuteira { get; set; }

        public MeioCampo(string nome, int numero, Chuteira chuteira)
        {
            Nome = nome;
            Numero = numero;
            Chuteira = chuteira;
        }

        public string PassarBola(Atacante atacante)
        {
            return $"{Nome} fez um lindo passe para {atacante.Nome}.";
        }
    }
}
