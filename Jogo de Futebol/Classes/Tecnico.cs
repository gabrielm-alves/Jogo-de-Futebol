namespace JogoDeFutebolWPF.Classes
{
    public class Tecnico
    {
        public string Nome { get; set; }

        public Tecnico(string nome)
        {
            Nome = nome;
        }

        public string MotivarTime()
        {
            return $"{Nome} está motivando o time para continuar jogando com raça!";
        }
    }
}
