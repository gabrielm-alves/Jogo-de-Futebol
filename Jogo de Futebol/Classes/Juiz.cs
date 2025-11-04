namespace JogoDeFutebolWPF.Classes
{
    public class Juiz
    {
        public string Nome { get; set; }
        public string Funcao { get; set; }

        public Juiz(string nome, string funcao)
        {
            Nome = nome;
            Funcao = funcao;
        }

        public string IniciarPartida()
        {
            return $"O juiz {Nome} ({Funcao}) apitou e o jogo começou!";
        }

        public string MarcarFalta()
        {
            return $"{Nome} marcou uma falta perigosa!";
        }

        public string EncerrarPartida()
        {
            return $"O juiz {Nome} encerrou a partida!";
        }
    }
}
