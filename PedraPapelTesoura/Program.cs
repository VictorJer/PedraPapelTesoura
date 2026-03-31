internal class Program
{
    private static void Main(string[] args)
    {
        // Pedra, Papel e Tesoura
        Console.WriteLine("--------------------------------------------");
        Console.WriteLine("Bem-vindo ao jogo Pedra, Papel e Tesoura!");
        Console.WriteLine("--------------------------------------------");

        while (true)
        {
            int escolhaUsuario = Jogar();

            Random random = new Random();
            int escolhaComputador = random.Next(1, 4);
            string escolhaComputadorTexto = escolhaComputador switch
            {
                1 => "Pedra",
                2 => "Papel",
                3 => "Tesoura",
                _ => ""
            };

            ExibirResultado(escolhaUsuario, escolhaComputador, escolhaComputadorTexto);

        }


    }

    static int Jogar()
    {
        // Lógica do jogo 
        Console.WriteLine("Escolha uma opção:");
        Console.WriteLine("1 - Pedra");
        Console.WriteLine("2 - Papel");
        Console.WriteLine("3 - Tesoura");
        Console.WriteLine("0 - Sair");
        Console.Write("Digite o número da sua escolha: ");
        int escolhaUsuario = Convert.ToInt32(Console.ReadLine());

        return escolhaUsuario;
    }
    static void ExibirResultado(int escolhaUsuario, int escolhaComputador, string escolhaComputadorTexto)
    {
        // Lógica para exibir o resultado do jogo
        switch (escolhaUsuario)
        {
            case 1:
                Console.WriteLine($"Você escolheu Pedra. O computador escolheu {escolhaComputadorTexto}.");
                if (escolhaComputador == 1)
                    Console.WriteLine("Empate!");
                else if (escolhaComputador == 2)
                    Console.WriteLine("Você perdeu!");
                else
                    Console.WriteLine("Você ganhou!");
                break;
            case 2:
                Console.WriteLine($"Você escolheu Papel. O computador escolheu {escolhaComputadorTexto}.");
                if (escolhaComputador == 1)
                    Console.WriteLine("Você ganhou!");
                else if (escolhaComputador == 2)
                    Console.WriteLine("Empate!");
                else
                    Console.WriteLine("Você perdeu!");
                break;
            case 3:
                Console.WriteLine($"Você escolheu Tesoura. O computador escolheu {escolhaComputadorTexto}.");
                if (escolhaComputador == 1)
                    Console.WriteLine("Você perdeu!");
                else if (escolhaComputador == 2)
                    Console.WriteLine("Você ganhou!");
                else
                    Console.WriteLine("Empate!");
                break;
            case 0:
                Console.WriteLine("Obrigado por jogar! Até a próxima.");
                return;
            default:
                Console.WriteLine("Opção inválida. Por favor, tente novamente.");
                break;
        }
    }
}