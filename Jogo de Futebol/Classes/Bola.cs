namespace JogoDeFutebolWPF.Classes
{
    public class Bola
    {
        public string Marca { get; set; }

        public Bola(string marca = "Adidas")
        {
            Marca = marca;
        }

        public string Rolando()
        {
            return $"A bola {Marca} está rolando em campo!";
        }
    }
}
