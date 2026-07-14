/*
// A Fila de Iniciativa do Combate RPG

using System;
using System.Linq;
using System.Collections.Generic;

namespace CombateRPG;

public class Program
{
    public static void Main()
    {
        List<string> filaCombate = new List<string> { "Guerreiro", "Mago", "Goblin A", "Goblin B" };

        Console.WriteLine("Lista inicial de combatentes: \n");
        foreach (string manos in filaCombate)
        {
            Console.WriteLine($"{manos}");
        }

        filaCombate.Insert(2, "Ladino Inimigo");

        Console.WriteLine("\nUm ladino inimigo apareceu na jogada! A nova lista agora é: \n");
        foreach (string manos in filaCombate)
        {
            Console.WriteLine($"{manos}");
        } //como ainda não sei fazer funções, preciso repetir o 'foreach'

        string atacanteAtual = filaCombate[0];
        Console.WriteLine($"\n[Turno] --- {atacanteAtual} atacou!!");
        Console.WriteLine("Ele deu dano no Goblin A, mas não o matou.");

        filaCombate.Remove(atacanteAtual);
        filaCombate.Add(atacanteAtual);

        atacanteAtual = filaCombate[0];
        Console.WriteLine($"\n[Turno] --- {atacanteAtual} atacou!!");
        Console.WriteLine($"O {atacanteAtual} matou o oponente Goblin A!");
        filaCombate.Remove("Goblin A");

        filaCombate.Remove(atacanteAtual);
        filaCombate.Add(atacanteAtual);

        Console.WriteLine("\nFim de Turno! A lista de combatentes ficou sendo:");
        foreach (string manos in filaCombate)
        {
            Console.WriteLine($"{manos}");
        }
    }
}
*/