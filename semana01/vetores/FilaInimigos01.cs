/*
using System;
using System.Collections.Generic; //essencial para listas

namespace FilaInimigos01;

public class Program
{
    public static void Main()
    {
        List<string> enemyWave = new List<string>();
        Console.WriteLine("Digite o nome do primeiro inimigo:");
        string enemy01 = Console.ReadLine();

        Console.WriteLine("Digite o nome do segundo inimigo:");
        string enemy02 = Console.ReadLine();

        Console.WriteLine("Digite o nome do terceiro inimigo:");
        string enemy03 = Console.ReadLine();

        enemyWave.Add(enemy01);
        enemyWave.Add(enemy02);
        enemyWave.Add(enemy03);

        Console.WriteLine("\nSeus inimigos são:");
        foreach (string enemy in enemyWave)
        {
            Console.WriteLine($"{enemy}");
        }

        Console.WriteLine($"\nO inimigo {enemyWave[0]} morreu! Agora resta de inimigos: ");
        enemyWave.Remove(enemyWave[0]);
        foreach (string enemy in enemyWave)
        {
            Console.WriteLine($"{enemy}");
        }
    }
}
*/