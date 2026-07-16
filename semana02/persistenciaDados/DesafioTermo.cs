//Fazendo um teste com o joguinho do termo
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace ProjetoDidi;

public class DesafioTermo
{
    public static void JogarTermo()
    {
        string arquivo = "termoArquivo.csv";
        string pasta = "SavesDoJogo";
        Directory.CreateDirectory(pasta); //se já existir, ele não faz nada
        string caminhoArquivo = Path.Combine(pasta, arquivo);

        //Criando lista onde os dados do usuário serão salvos
        List<string> linhaCSV = new List<string>();

        //Se o arquivo não existir, ele fará a primeira linha
        VerificarArquivo(caminhoArquivo, linhaCSV);

        //Puxando dados antigos salvos para fazer o cadastro e login
        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        //Cadastrando ou Logando o usuário (ainda bem simples)
        Console.WriteLine("""
                Bem vindo ao nosso sistema de jogos do Termo! O que você deseja fazer?
                (digite o número associado com as opções possíveis)
                1 - Cadastrar uma nova conta
                2 - Entrar em uma conta já existente
                3 - Sair do jogo

                """);
        int escolhaUsuario = Convert.ToInt32(Console.ReadLine());

        //Fazendo as informações do usuário no login serem dados fora do 'While' para uso geral
        int informacoesUser = 0;

        while (true)
        {
            bool opcaoCerta = false;

            switch (escolhaUsuario)
            {
                case 1:
                    informacoesUser = CadastrarConta(dadosSalvos, linhaCSV, caminhoArquivo);
                    dadosSalvos = File.ReadAllLines(caminhoArquivo);
                    opcaoCerta = true;
                    break;

                case 2:
                    informacoesUser = LogarUsuario(dadosSalvos, linhaCSV);
                    if (informacoesUser != 0)
                    {
                        opcaoCerta = true;
                    }
                    else
                    {
                        Console.WriteLine("Nome de Jogador não encontrado. Tente novamente\n");
                        Console.WriteLine("Escolha sua opção para cadastrar(1), logar(2) ou sair(3)\n");
                        escolhaUsuario = Convert.ToInt32(Console.ReadLine());
                    }

                    break;

                case 3:
                    Console.WriteLine("Saindo do Jogo.");
                    opcaoCerta = true;
                    break;

                default:
                    Console.WriteLine("Opção Inválida. Tente Novamente\n");
                    escolhaUsuario = Convert.ToInt32(Console.ReadLine());
                    break;
            }

            if (opcaoCerta)
            {
                break;
            }
        }

        while (true)
        {
            bool sairJogo = false;

            Console.WriteLine("""

                O que você deseja fazer (digite o número associado com a opção):
                1- Jogar
                2- Ver Pontuação
                3- Salvar
                4- Salvar e Sair

                """);
            escolhaUsuario = Convert.ToInt32(Console.ReadLine());

            switch (escolhaUsuario)
            {
                case 1:
                    Jogar(dadosSalvos, informacoesUser);
                    break;

                case 2:
                    VerPontuacao(informacoesUser, dadosSalvos);
                    break;

                case 3:
                    SalvarJogo(dadosSalvos, caminhoArquivo);
                    break;

                case 4:
                    Console.WriteLine("\nSalvando e Saindo do Jogo...\n");
                    SalvarJogo(dadosSalvos, caminhoArquivo);
                    sairJogo = true;
                    break;

                default:
                    Console.WriteLine("Opção Inválida. Tente Novamente\n");
                    break;
            }

            if (sairJogo)
            {
                Console.WriteLine("Saindo do Jogo...");
                break;
            }
        }

        Console.WriteLine("\n\nFim do Programa!!");
    }

    //Método para verificar se o arquivo já existe
    public static void VerificarArquivo(string caminhoArquivo, List<string> linhaCSV)
    {
        if (!File.Exists(caminhoArquivo))
        {
            string primeiraLinha = "Jogador,Id,PartidasTotais,PartidasPerdidas,PartidasGanhas";
            linhaCSV.Add(primeiraLinha);
            File.AppendAllLines(caminhoArquivo, linhaCSV);
        }
    }

    //Método para cadastrar uma nova conta de usuário
    public static int CadastrarConta(string[] dadosSalvos, List<string> linhaCSV, string caminhoArquivo)
    {
        Console.WriteLine("Cadastrando uma nova conta!!");
        Console.WriteLine("Digite o nome do seu novo usuário:");
        string novoUser = Console.ReadLine() ?? "";

        while (novoUser == "" || novoUser.Contains(','))
        {
            Console.WriteLine("Nome de usuário inválido. Tente novamente com ao menos um caractere e sem vírgula.");
            novoUser = Console.ReadLine() ?? "";
        }

        while (true)
        {
            bool verificador = true;

            for (int i = 1; i < dadosSalvos.Length; i++)
            {
                string[] linhaAtual = dadosSalvos[i].Split(",");
                string nomeUsuario = linhaAtual[0];

                if (novoUser == nomeUsuario)
                {
                    verificador = false;
                    break;
                }
            }

            if (!verificador)
            {
                Console.WriteLine("Nome de usuário já existente. Tente outro nome.");
                novoUser = Console.ReadLine() ?? "";

                while (novoUser == "" || novoUser.Contains(','))
                {
                    Console.WriteLine("Nome de usuário inválido. Tente novamente com ao menos um caractere e sem vírgula.");
                    novoUser = Console.ReadLine() ?? "";
                }
            }
            else
            {
                break;
            }
        }

        //Calculando o novo Id do Usuário
        int id = (dadosSalvos.Length + 1);

        string novoDado = $"{novoUser},{id},0,0,0";
        linhaCSV.Add(novoDado);
        File.AppendAllLines(caminhoArquivo, linhaCSV);
        return (dadosSalvos.Length);
    }

    //Método para logar uma nova conta de usuário
    public static int LogarUsuario(string[] dadosSalvos, List<string> linhaCSV)
    {
        int dadosJogador = 0;

        Console.WriteLine("Digite o nome do seu usuário:");
        string nomeUser = Console.ReadLine() ?? "";

        //fazendo lógica de puxar usuários e ver se algum bate com o nome dado
        for (int i = 1; i < dadosSalvos.Length; i++)
        {
            string[] linhaAtual = dadosSalvos[i].Split(",");
            string nomeUsuario = linhaAtual[0];

            if (nomeUser == nomeUsuario)
            {
                Console.WriteLine("Nome encontrado com sucesso!!");
                dadosJogador = i;
                break;
            }
        }

        return dadosJogador;
    }

    //Método para verificar pontuação atual do seu jogador
    public static void VerPontuacao(int informacoesUser, string[] dadosSalvos)
    {
        //Pegando os valores e salvando para exibi-los
        string[] dadosUser = dadosSalvos[informacoesUser].Split(",");

        Console.WriteLine($"""
            Aqui estão os seus dados completos!!
            Nome do Jogador: {dadosUser[0]}
            Id do Jogador: {dadosUser[1]}
            Quantidade de partidas totais jogadas: {dadosUser[2]}
            Quantidade de partidas perdidas {dadosUser[3]}
            Quantidade de partidas vencidas: {dadosUser[4]}


            """);
    }

    //Método para salvar o jogo
    public static void SalvarJogo(string[] dadosSalvos, string caminhoArquivo)
    {
        File.WriteAllLines(caminhoArquivo, dadosSalvos);
        Console.WriteLine("Arquivo Salvo com Sucesso!!");
    }

    //Método Principal de Jogar o Termo
    public static void Jogar(string[] dadosSalvos, int informacoesUser)
    {
        //explicando regras para o usuário
        Console.WriteLine("""

            Regras do Jogo:
            1 - Todas as palavras possuem 5 letras.
            2 - Não há letras repetidas ou palavras acentuadas.
            3 - Você terá 6 tentativas para tentar desocobrir a palavra.
            4 - Se a letra estiver entre <>, significa que você acertou a posição e a letra!
            5 - Se a letra estiver entre (), significa que você acertou a letra, mas errou a posição!
            6 - Se a letra estiver entre **, significa que essa letra não está na palavra.
            7 - Só será válido para suas tentativas palavras com 5 letras e os 26 caracteres do alfabeto.
            8 - Letras como 'ç', 'á' ou 'É' não são permitidas

            """);

        //puxando dados do usuário
        string[] dadosUser = dadosSalvos[informacoesUser].Split(",");
        string nomeUser = dadosUser[0];
        int idUser = Convert.ToInt32(dadosUser[1]);
        int partidasJogadas = Convert.ToInt32(dadosUser[2]);
        int partidasPerdidas = Convert.ToInt32(dadosUser[3]);
        int partidasVencidas = Convert.ToInt32(dadosUser[4]);

        //Aplicando lógica do jogo

        //salvando as variáveis que serão usadas
        List<string> listaLetras = new List<string>();
        bool vencedor = false;
        int acertos = 0;

        //fazendo lista de palavras que irão ser escolhida aleatoriamente
        string[] listaPalavras = ["telha", "julia", "calvo", "zebra", "preto", "bingo", "bravo", "vedar", "beijo", "noite"];

        //gerando palavra sorteada
        Random dado = new Random();
        int palavraSorteada = dado.Next(0, 10); //gera valor de 0 a 9

        bool validadorPalavra = false;

        for (int i = 1; i <= 6; i++)
        {
            //verificando se ele acertou
            acertos = 0;

            //reiniciando partida
            validadorPalavra = false;
            listaLetras.Clear();

            Console.WriteLine($"Digite a palavra --- tentativa número {i}:");
            string tentativaUser = Console.ReadLine() ?? "";
            string tentativaLimpa = tentativaUser.Trim().ToLower();

            while (!validadorPalavra)
            {
                if (tentativaLimpa.Length != 5)
                {
                    Console.WriteLine("""

                        Palavra não permitida. Tente novamente.
                        Escolha a palavra:

                        """);
                    tentativaUser = Console.ReadLine() ?? "";
                    tentativaLimpa = tentativaUser.Trim().ToLower();
                }
                else
                {
                    validadorPalavra = true;
                }
            }

            //Verificando acertos e erros
            for (int j = 0; j < 5; j++)
            {
                if (listaPalavras[palavraSorteada].Contains($"{tentativaLimpa[j]}"))
                {
                    if (listaPalavras[palavraSorteada][j] == tentativaLimpa[j])
                    {
                        listaLetras.Add($"<{tentativaLimpa[j]}>");
                        acertos++;
                    }
                    else
                    {
                        listaLetras.Add($"({tentativaLimpa[j]})");
                    }
                }
                else
                {
                    listaLetras.Add($"*{tentativaLimpa[j]}*");
                }
            }

            //Mostrando resultado da tentativa para o usuário
            Console.WriteLine($"""
                Sua tentativa: {tentativaLimpa}
                Seu resultado: {listaLetras[0]} {listaLetras[1]} {listaLetras[2]} {listaLetras[3]} {listaLetras[4]}

                """);

            if (acertos == 5)
            {
                Console.WriteLine("Você ganhou o jogo! Parabéns!!");
                vencedor = true;
                break;
            }
        }

        if (acertos < 5)
        {
            Console.WriteLine($"""
                    Fim de Jogo!! Quem sabe na próxima?
                    A palavra correta era {listaPalavras[palavraSorteada]}
                    """);
        }

        //Salvando resultados
        partidasJogadas++;

        if (vencedor)
        {
            partidasVencidas++;
        }
        else
        {
            partidasPerdidas++;
        }

        dadosSalvos[informacoesUser] = $"{nomeUser},{idUser},{partidasJogadas},{partidasPerdidas},{partidasVencidas}";
    }
}