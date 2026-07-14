/*
// O Painel de Atributos da Guilda

using System;
using System.Linq;
using System.Collections.Generic;

namespace AtributosGuilda;

public class Program
{
    public static void Main()
    {
        List<int> poderDosHerois = new List<int> { 450, 120, 890, 320, 1500, 600 };

        int heroiFraco = poderDosHerois.Min();
        int heroiForte = poderDosHerois.Max();
        int somaPoderes = poderDosHerois.Sum();

        Console.WriteLine($"""
            De acordo com o analisado entre os 6 heróis, temos:
            - O herói mais fraco tem {heroiFraco} pontos de poder.
            - O herói mais forte tem {heroiForte} pontos de poder. 
            - A soma total dos poderes dos 6 heróis é {somaPoderes}.
            """);

        Console.WriteLine("\nO boss possui uma barreira de entrada! Somente os heróis com 400 pontos de poder ou mais entrarão na sua masmorra.");

        List<int> heroisAptos = poderDosHerois.Where(poder => poder >= 400).ToList();

        Console.WriteLine($"\nSomente {heroisAptos.Count} heróis poderão enfrentar o boss de acordo com seu nível atual de força. O nível de poder desses 4 são:");

        foreach (int valor in heroisAptos)
        {
            Console.WriteLine($"{valor}");
        }

        List<int> forteAoFraco = heroisAptos.OrderByDescending(poder => poder).ToList();

        Console.WriteLine("\nLista de força do maior para o menor:");

        foreach (int forca in forteAoFraco)
        {
            Console.WriteLine($"{forca}");
        }
    }
}
*/