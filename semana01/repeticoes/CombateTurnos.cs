/*
using System;

namespace CombateTurnos;

public class Program
{
    public static void Main()
    {
        //variáveis iniciais do sistema
        double vidaJogador = 100.0;
        double danoJogador = 15.5;

        double vidaChefao = 150.0;
        double danoChefao = 12.0;

        int turno = 1;
        string vencedor = "";

        while (vidaJogador > 0 && vidaChefao > 0)
        {
            Console.WriteLine($"\n --- Turno {turno} --- ");

            vidaChefao -= danoJogador;
            if (vidaChefao <= 0)
            {
                vencedor = "Jogador";
                break;
            }

            vidaJogador -= danoChefao;
            if (vidaJogador <= 0)
            {
                vencedor = "Chefão!";
                break;
            }

            Console.WriteLine($"""
                Situação atual do Jogo:
                Vida do Jogador: {vidaJogador:F1}
                Vida do Chefão: {vidaChefao:F1}
                """);

            Console.WriteLine($"\nAperte qualquer tecla para irmos para a rodada {turno + 1}.");
            Console.ReadKey();

            turno++;
        }

        Console.WriteLine($"Fim das rodadas! A vitória foi do {vencedor}!");
        if (vencedor == "Jogador")
        {
            Console.WriteLine("Parabéns, Jogador! Você provou seu valor e foi muito bem na partida!");
        }
        else
        {
            Console.WriteLine("Ehhh... não foi dessa vez. Game Over!");
        }

        //Esse programa poderia ser melhorado usando o Random (conceito novo)
    }
}
*/