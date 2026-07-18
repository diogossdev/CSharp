/*
//script do desafio do gerenciamento bancário
using System;

namespace ProjetoDidi;

public class Program
{
    public static void Main()
    {
        Funcionalidades.IniciarArquivo();
        bool loginConcluido = false;
        bool sairSistema = false;
        bool cadastroConcluido = false;

        PessoaFisica novoUser = new PessoaFisica();
        Banco bancoAtual = new Banco();

        while (true)
        {

            Console.WriteLine("""

                Bem-Vindo ao seu banco Digital DidiBanks! O que deseja fazer hoje (digite o número relacionado com a opção):
                1 - Cadastrar novo usuário
                2 - Entrar numa conta já existente
                3 - Sair

                """);
            int respostaUser = Convert.ToInt32(Console.ReadLine());

            switch (respostaUser)
            {
                case 1:
                    Console.WriteLine("\nDigite o nome do seu usuário: ");
                    string nomeUser = Console.ReadLine() ?? string.Empty;
                    bool userExiste = Funcionalidades.VerificarNome(nomeUser);
                    if (userExiste)
                    {
                        Console.WriteLine("\nErro --- Nome de usuário já existente.");
                        break;
                    }
                    else
                    {
                        cadastroConcluido = true;
                    }

                    if (cadastroConcluido)
                    {
                        Console.WriteLine("\nDigite a senha do seu usuário: ");
                        string senhaUser = Console.ReadLine() ?? "";

                        novoUser.Username = nomeUser;
                        novoUser.Senha = senhaUser;
                        Funcionalidades.Salvar(novoUser.Username, novoUser.Senha, 0.00);

                        Console.WriteLine("\nNovo usuário cadastrado com sucesso!!");
                    }
                    break;

                case 2:
                    Console.WriteLine("\nDigite o nome do seu usuário");
                    string nomeLogin = Console.ReadLine() ?? "";

                    Console.WriteLine("\nDigite a senha do seu usuário");
                    string senhaLogin = Console.ReadLine() ?? "";

                    bool verificarLogin = Funcionalidades.VerificarNomeSenha(nomeLogin, senhaLogin);

                    if (verificarLogin)
                    {
                        novoUser.Username = nomeLogin;
                        novoUser.Senha = senhaLogin;
                        Console.WriteLine("\nUsuário encontrado com sucesso!! Redirecionando para sua conta bancária.");
                        loginConcluido = true;


                    }
                    else
                    {
                        Console.WriteLine("\nUsuário ou Senha incorretos. Tente novamente.");
                    }

                    break;

                case 3:
                    Console.WriteLine("\nSaindo do Sistema...");
                    sairSistema = true;
                    break;

                default:
                    Console.WriteLine("\nOpção Inválida. Tente novamente.");
                    break;
            }

            if (loginConcluido || sairSistema || cadastroConcluido)
            {
                break;
            }
        }

        //puxando dados do usuário
        if (loginConcluido || cadastroConcluido)
        {
            double saldoUsuario = Funcionalidades.VerificarSaldo(novoUser.Username);
            if (saldoUsuario == -1)
            {
                Console.WriteLine("ERRO");
            }
            else
            {
                bancoAtual.Saldo = saldoUsuario;
            }
        }

        while (!sairSistema)
        {
            Console.WriteLine("""

                Digite o número relacionado com o que você deseja fazer:
                1 - Depositar dinheiro na conta:
                2 - Sacar dinheiro da sua conta:
                3 - Verificar saldo atual
                4 - Sair

                """);
            int respostaUser = Convert.ToInt32(Console.ReadLine());

            switch (respostaUser)
            {
                case 1:
                    Console.WriteLine("Digite o valor do depósito: ");
                    double valorDeposito = Convert.ToDouble(Console.ReadLine());

                    bool verificarDeposito = bancoAtual.Depositar(valorDeposito);

                    if (verificarDeposito)
                    {
                        Funcionalidades.Salvar(novoUser.Username, novoUser.Senha, bancoAtual.Saldo);
                        Console.WriteLine($"\nDepósito concluído com sucesso! Agora você tem {bancoAtual.Saldo:F2}R$ no banco.");
                    }
                    else
                    {
                        Console.WriteLine("--- ERRO ---");
                    }

                    break;

                case 2:
                    Console.WriteLine("Digite o valor do saque: ");
                    double valorSaque = Convert.ToDouble(Console.ReadLine());
                    bool saqueFeito = bancoAtual.Sacar(valorSaque);

                    if (saqueFeito)
                    {
                        Console.WriteLine($"\nSaque concluído com sucesso! Agora você tem {bancoAtual.Saldo:F2}R$ no banco.");
                        Funcionalidades.Salvar(novoUser.Username, novoUser.Senha, bancoAtual.Saldo);
                    }
                    else
                    {
                        Console.WriteLine($"\nO saque não foi possível ser feito. Você continua com {bancoAtual.Saldo:F2}R$ no banco.");
                    }
                    break;

                case 3:
                    Console.WriteLine($"\nVocê atualmente tem {bancoAtual.Saldo:F2}R$ no banco!");
                    break;

                case 4:
                    Console.WriteLine("Saindo do banco, tenha um ótimo dia!!");
                    sairSistema = true;
                    break;

                default:
                    Console.WriteLine("\nValor Inválido. Tente novamente.");
                    break;
            }
        }

        Console.WriteLine("\n\nPrograma encerrado!!");
    }
}
*/