/*
//Fazendo um gerenciador de compras

using System;
using System.IO;
using System.Collections.Generic;

namespace GerenciadorDeCompras;

public class Program
{
    public static void Main()
    {
        string arquivo = "arquivoGerenciamentoCompras.txt";
        string pasta = "SalvadorCSV";
        Directory.CreateDirectory(pasta);

        string caminhoArquivo = Path.Combine(pasta, arquivo);

        if (!File.Exists(caminhoArquivo))
        {
            string[] cabecario = { "compras,data,valor_total" };
            File.WriteAllLines(caminhoArquivo, cabecario);
        }

        //lendo o arquivo atual
        string[] dadosSalvos = File.ReadAllLines(caminhoArquivo);

        //criando variáveis que serão usadas
        List<string> linhaCSV = new List<string>();
        bool validador = false;

        //Fazendo lógica principal em loop
        while (true)
        {
            Console.WriteLine("""

                Digite o número da opção que você deseja fazer de acordo com o comando:
                1 - Criar nova Lista de Compras
                2 - Excluir histórico de compras e Sair
                3 - Visualizar compras totais
                4 - Salvar compras atuais
                5 - Salvar e Sair

                """);
            int opcaoUser = Convert.ToInt32(Console.ReadLine());

            switch (opcaoUser)
            {
                case 1:
                    CriarLista(linhaCSV);
                    break;

                case 2:
                    ExcluirLista(dadosSalvos, caminhoArquivo);
                    validador = true;
                    break;

                case 3:
                    VisualizarCompras(dadosSalvos);
                    break;

                case 4:
                    Salvar(linhaCSV, caminhoArquivo);
                    dadosSalvos = File.ReadAllLines(caminhoArquivo);
                    linhaCSV.Clear();
                    break;

                case 5:
                    SalvarSair(linhaCSV, caminhoArquivo);
                    validador = true;
                    break;

                default:
                    Console.WriteLine("Valor Inválido. Tente novamente.");
                    break;
            }

            if (validador)
            {
                break;
            }
        }

        Console.WriteLine("\nFim do Programa!");
    }

    //Método para criar novas listas de compras
    public static void CriarLista(List<string> linhaCSV)
    {
        Console.WriteLine("""

            Você escolheu criar uma nova lista de compras!!
            Digite as informações a seguir para salvar essa nova compra:
            OBS.: a lista das compras deve ser preenchida entre parênteses ();
            OBS.: a lista deve ser feita usando > (maior que) e não , (vírgula).

            """);

        Console.WriteLine("Digite a compra de itens feita: ");
        string compras = Console.ReadLine() ?? "";
        Console.WriteLine("Digite a data que foi realizada a compra: ");
        string data = Console.ReadLine() ?? "";
        Console.WriteLine("Digite o valor total da compra feita: ");
        string valor_total = Console.ReadLine() ?? "";

        Console.WriteLine("Nova lista de compras adicionada com sucesso!");
        string linhaNova = $"{compras},{data},{valor_total}";
        linhaCSV.Add(linhaNova);
    }

    //Método para Excluir o histórico de compras
    public static void ExcluirLista(string[] dadosSalvos, string caminhoArquivo)
    {
        Console.WriteLine("Excluindo lista completa...");
        File.Delete(caminhoArquivo);
        Console.WriteLine("Todo o histórico de listas foi excluído com sucesso!");
    }

    //Método para Visualizar todo o histórico de compras
    public static void VisualizarCompras(string[] dadosSalvos)
    {
        for (int i = 1; i < dadosSalvos.Length; i++)
        {
            string[] linhaAtual = dadosSalvos[i].Split(",");
            string compras_atuais = linhaAtual[0];
            string data_atual = linhaAtual[1];
            string valor = linhaAtual[2];
            Console.WriteLine($"""

                ---- Lista ----
                Compras: {compras_atuais}
                Data: {data_atual}
                Valor: {valor}
                """);
        }

        Console.WriteLine("Fim das Listas!");
    }

    //Método para Salvar e Continuar no programa
    public static void Salvar(List<string> linhaCSV, string caminhoArquivos)
    {
        Console.WriteLine("Salvando o Programa...");
        File.AppendAllLines(caminhoArquivos, linhaCSV);

        Console.WriteLine("Valores Salvos com Sucesso!!\n");
    }

    //Método para Salvar e Sair do Programa
    public static void SalvarSair(List<string> linhaCSV, string caminhoArquivos)
    {
        Console.WriteLine("Salvando o Programa...");
        File.AppendAllLines(caminhoArquivos, linhaCSV);

        Console.WriteLine("Valores Salvos com Sucesso!! Fechando Programa...");
    }
}
*/