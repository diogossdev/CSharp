/*
//minha primeira aplicação C# com funções!!
using System;
using System.Linq;
using System.Collections.Generic;

namespace CalcularMedia;

public class Program
{
    public static void Main()
    {
        double nota01 = 0.0;
        double nota02 = 0.0;

        while (true)
        {
            Console.WriteLine("Digite sua primeira nota:");
            nota01 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite sua segunda nota:");
            nota02 = Convert.ToDouble(Console.ReadLine());

            if ((nota01 >= 0.0 && nota01 <= 10.0) && (nota02 >= 0.0 && nota02 <= 10.0))
            {
                break;
            }
            else
            {
                Console.WriteLine("Nota Inválida. Tente Novamente.\n");
            }
        }

        double mediaAritmetica = MediaAritmetica(nota01, nota02);
        VerificarAprovacao(mediaAritmetica);

    }

    public static double MediaAritmetica(double nota01, double nota02)
    {
        return (nota01 + nota02) / 2;
    }

    public static void VerificarAprovacao(double mediaAritmetica)
    {
        Console.WriteLine($"Sua média ficou igual a {mediaAritmetica:F1}");

        if (mediaAritmetica >= 7.0)
        {
            Console.WriteLine("Aluno Aprovado!");
        }
        else
        {
            Console.WriteLine("Aluno Reprovado!");
        }
    }
}
*/