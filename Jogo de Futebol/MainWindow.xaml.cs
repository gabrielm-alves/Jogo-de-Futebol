using JogoDeFutebolWPF.Classes; // Ajuste conforme o namespace real da sua pasta "Classes"
using System;
using System.Text;
using System.Windows;

namespace JogoDeFutebolWPF.Classes
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder jogo = new StringBuilder();

            // Objetos principais
            Bola bola = new Bola();
            Trave trave = new Trave();
            Chuteira chuteira = new Chuteira("Nike Mercurial");
            Juiz juiz = new Juiz("Carlos", "Central");

            // Jogadores
            Goleiro goleiro = new Goleiro("Alisson", 1, chuteira);
            Zagueiro zagueiro = new Zagueiro("Marquinhos", 4, chuteira);
            MeioCampo meioCampo = new MeioCampo("Casemiro", 8, chuteira);
            Atacante atacante = new Atacante("Vinícius Jr", 11, chuteira);

            // Técnico e time
            Tecnico tecnico = new Tecnico("Ancelotti");
            BancoDeReservas banco = new BancoDeReservas();
            Time time = new Time("Real Madrid", tecnico, banco);

            // Agregação: adiciona jogadores ao time
            time.AdicionarJogador(goleiro);
            time.AdicionarJogador(zagueiro);
            time.AdicionarJogador(meioCampo);
            time.AdicionarJogador(atacante);

            // Composição: banco de reservas pertence ao time
            banco.AdicionarReserva("Rodrygo");
            banco.AdicionarReserva("Modric");
            banco.AdicionarReserva("Valverde");

            // Simulação do jogo
            jogo.AppendLine("=== INÍCIO DO JOGO ===");
            jogo.AppendLine(juiz.IniciarPartida());
            jogo.AppendLine();

            jogo.AppendLine(time.ExibirTime());
            jogo.AppendLine();

            jogo.AppendLine(meioCampo.PassarBola(atacante));
            jogo.AppendLine(atacante.Chutar(bola));
            jogo.AppendLine(goleiro.Defender(trave));
            jogo.AppendLine(juiz.MarcarFalta());
            jogo.AppendLine(atacante.Chutar(bola));
            jogo.AppendLine("⚽ GOOOOOL!!! ⚽");
            jogo.AppendLine();

            jogo.AppendLine(tecnico.MotivarTime());
            jogo.AppendLine(juiz.EncerrarPartida());
            jogo.AppendLine("=== FIM DO JOGO ===");

            txtSaida.Text = jogo.ToString();
        }

        private void btnLimpar_Click(object sender, RoutedEventArgs e)
        {
            txtSaida.Clear();
        }
    }
}
