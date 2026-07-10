/*
 using System;

namespace CalculadoraSimples;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("""
            Digite o símbolo da calculadora:
            + -> somar
            - -> subtrair
            * -> multiplicar
            / -> dividir
            """);
        string sinal = Console.ReadLine();

        Console.WriteLine("Agora digite o 1° número:");
        double numero01 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Agora digite o 2° número:");
        double numero02 = Convert.ToDouble(Console.ReadLine());

        double resultado = 0;
        if (sinal == "+")
        {
            resultado = numero01 + numero02;
        }
        else if (sinal == "-")
        {
            resultado = numero01 - numero02;
        }
        else if (sinal == "*")
        {
            resultado = numero01 * numero02;
        }
        else if (sinal == "/")
        {
            resultado = numero01 / numero02;
        }

        Console.WriteLine($"{numero01} {sinal} {numero02} = {resultado:F2}");
        Console.ReadKey();
    }
}
*/