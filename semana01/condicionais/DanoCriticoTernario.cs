/*
using System;

namespace DanoCritico;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Digite quanto de dano você causou num golpe com seu personagem: ");
        double danoCausado = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("O dano que seu personagem causou foi dano crítico? (s/n)");
        char danoCritico = Convert.ToChar(Console.ReadLine());

        bool foiCritico = (danoCritico == 's');
        danoCausado = (foiCritico == true) ? (danoCausado * 2) : (danoCausado);

        Console.WriteLine($"Dano causado pelo usuário: {danoCausado:F2}");
    }
}
*/