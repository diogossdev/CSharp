/*
//Testando a persistência de dados
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class Program
{
    public static void Main()
    {
        string arquivo = "arquivo_salvador.csv";
        string nomeDaPasta = "SavesDoJogo";
        Directory.CreateDirectory(nomeDaPasta);
        string caminhoDoAquivo = Path.Combine(nomeDaPasta, arquivo);

        List<string> LinhasArquivos = new List<string>();

        if (!File.Exists(caminhoDoAquivo))
        {
            //Se o arquivo já existir, ele não cria novamente agora a primeira linha
            string primeiraLinha = "Jogador,Moedas,Level";
            LinhasArquivos.Add(primeiraLinha);
        }

        Console.WriteLine("\nDigite o seu nome:");
        string jogador = Console.ReadLine() ?? "";
        Console.WriteLine("\nDigite a quantidade de moedas que você tem:");
        double moedas = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("\nDigite o seu nível de personagem atual:");
        int level = Convert.ToInt32(Console.ReadLine());

        LinhasArquivos.Add($"{jogador},{moedas},{level}");

        File.AppendAllLines(caminhoDoAquivo, LinhasArquivos);

        string[] carregandoArquivo = File.ReadAllLines(caminhoDoAquivo);
        for (int i = 1; i < carregandoArquivo.Length; i++)
        {
            string[] divisaoLinhas = carregandoArquivo[i].Split(",");
            Console.WriteLine($"""

                Linha {i} ---
                Nome do Jogador: {divisaoLinhas[0]}
                Quantidade de Moedas: {divisaoLinhas[1]}
                Nível Atual: {divisaoLinhas[2]}

                """);
        }
    }
}
*/