/*
// Desafio: Sistema de Classificação de RPG Gamer 

using System;

namespace rpgGamer;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Qual é o seu nome?");
        string nomeJogador = Console.ReadLine();

        Console.WriteLine("Qual o nível do seu personagem?");
        int nivelPersonagem = Convert.ToInt32(Console.ReadLine());

        if (nivelPersonagem < 1)
        {
            Console.WriteLine("Nível de Jogador Inválido! Colocando nível 1 no seu jogador.");
            nivelPersonagem = 1;
        }

        string rankingJogador = "";

        if (nivelPersonagem >= 1 && nivelPersonagem <= 10)
        {
            rankingJogador = "Rank Bronze";
        }
        else if (nivelPersonagem <= 30)

        {
            rankingJogador = "Rank Prata";
        }
        else
        {
            rankingJogador = "Rank Ouro";
        }

        Console.WriteLine("Quantas moedas de ouro você possui?");
        double moedasOuro = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"""
            Nome do Jogador: {nomeJogador}
            Nível do Personagem: {nivelPersonagem}
            Classe de Rank: {rankingJogador}
            Iventário: {moedasOuro:F2} peças de ouro
            """);
        Console.ReadKey();
    }
} 
*/