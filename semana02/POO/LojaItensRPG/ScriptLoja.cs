namespace ProjetoDidi;

public class ScriptLoja
{
    public static void Iniciar()
    {
        //Criando variável de uso geral
        double ouro = 0;
        int escolhaUser = 0;
        bool sair = false;

        Console.WriteLine("Bem-Vindo ao sistema de compras! Digite primeiramente o seu nome:");

        string nomeUser = Console.ReadLine() ?? string.Empty;
        while (nomeUser == string.Empty)
        {
            Console.WriteLine("\nERRO --- tente novamente. Digite ao menos um caractere.");
            nomeUser = Console.ReadLine() ?? string.Empty;
        }

        Console.WriteLine("\nAgora digite a quantidade de ouro que você possui (em reais)!");
        while(!double.TryParse(Console.ReadLine(), out ouro))
        {
            Console.WriteLine("\nERRO --- tente novamente. Valor inválido");
        }

        Jogador jogador = new Jogador(nomeUser, ouro);
        Console.WriteLine("\nMoedas registradas com sucesso! Agora vamos ver os itens disponíveis!");

        Item pocao = new Item("Poção de Vida", 10.00);
        Item armadura = new Item("Armadura de Diamante", 49.99);

        while (true)
        {
            Console.WriteLine($"""
                --------- Loja do Digão ---------
                Digite o item que você deseja comprar (o número equivale ao item):
                1 - {pocao}
                2 - {armadura}
                3 - Sair

                """);

            while (!int.TryParse(Console.ReadLine(), out escolhaUser))
            {
                Console.WriteLine("\nERRO --- Digite um número válido.");
            }

            switch (escolhaUser)
            {
                case 1:
                    bool comprarPocao = jogador.ComprarItem(pocao);
                    if (comprarPocao)
                    {
                        Console.WriteLine("\nItem comprado com sucesso! Verificando status do jogador...");
                        Console.WriteLine(jogador);
                    }
                    else
                    {
                        Console.WriteLine("\nNão foi possível comprar o item. Ouro insuficiente.");
                    }
                    sair = true;
                    break;

                case 2:
                    bool comprarArmadura = jogador.ComprarItem(armadura);
                    if (comprarArmadura)
                    {
                        Console.WriteLine("\nItem comprado com sucesso! Verificando status do jogador...");
                        Console.WriteLine(jogador);
                    }
                    else
                    {
                        Console.WriteLine("\nNão foi possível comprar o item. Ouro insuficiente.");
                    }
                    sair = true;
                    break;

                case 3:
                    Console.WriteLine("\nSaindo do Jogo...");
                    break;

                default:
                    Console.WriteLine("Valor Inválido. Tente novamente.");
                    sair = true;
                    break;
            }

            if (sair)
            {
                break;
            }
        }

        Console.WriteLine("\nFim do Programa!!");
    }
}
