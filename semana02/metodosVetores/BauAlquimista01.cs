/*
// O Baú de Poções do Alquimista

using System;
using System.Linq;
using System.Collections.Generic;

namespace BauAlquimista;

public class Program
{
    public static void Main()
    {
        List<string> bauDePocoes = new List<string>();
        bauDePocoes.Add("Poção de Vida");
        bauDePocoes.Add("Poção de Mana");
        bauDePocoes.Add("Poção de Força");
        bauDePocoes.Add("Poção de Antídoto");

        bool estaFraco = false;

        Console.WriteLine($"O alquimista possui atualmente {bauDePocoes.Count()} poções!");

        Console.WriteLine("\nAperte algum botão para continuar a história.");
        Console.ReadKey();

        Console.WriteLine("\nO alquimista foi picado por uma cobra!! Verificando se ele possui antídoto...\n");

        if (bauDePocoes.Contains("Poção de Antídoto"))
        {
            Console.WriteLine("Antído usado com sucesso!");
            bauDePocoes.Remove("Poção de Antídoto");
        }
        else
        {
            Console.WriteLine("O alquimista não tinha antídoto. Ele está mais fraco agora.");
            estaFraco = true;
        }

        Console.WriteLine("\nAperte algum botão para continuar a história.");
        Console.ReadKey();

        Console.WriteLine("\nMostrando o inventário atualizado do alquimista!");
        foreach (string pocao in bauDePocoes)
        {
            Console.WriteLine($"{pocao}");
        }

        Console.WriteLine("\nAperte algum botão para continuar a história.");
        Console.ReadKey();


        switch (estaFraco)
        {
            case true:
                bauDePocoes.Clear();
                Console.WriteLine($"\nO alquimista foi roubado por um ladino! Ele agora está atualmente com {bauDePocoes.Count()} itens!");
                break;

            case false:
                Console.WriteLine($"\nO alquimista sofreu uma tentativa de assalto vindo de um ladino! Porém ele conseguiu escapar com todos os seus {bauDePocoes.Count()} itens!");
                break;
        }
    }
}
*/