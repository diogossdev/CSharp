/*
using System;

namespace SeletorArmas;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("""
          Escolha a sua classe de jogador! O número escolhido será sua classe selecionada.
          1 -> classe guerreiro
          2 -> classe mago
          3 -> classe arqueiro
         """);
        int escolhaJogador = Convert.ToInt32(Console.ReadLine());

        double multiplicadorDano = 0.0;
        int vidaBasica = 10;
        string classeJogador = "";
        bool validador = true;

        switch (escolhaJogador)
        {
            case 1:
                multiplicadorDano = 1.5;
                vidaBasica++;
                vidaBasica++;
                classeJogador = "Guerreiro";
                break;

            case 2:
                classeJogador = "Mago";
                multiplicadorDano = 2.0;
                vidaBasica++;
                break;

            case 3:
                classeJogador = "Arqueiro";
                multiplicadorDano = 1.2;
                break;

            default:
                Console.WriteLine("Opção Inválida.");
                validador = false;
                break;
        }

        if (validador)
        {
            Console.WriteLine($"""
             Pronto! Aqui vai suas configurações:
             Classe do Jogador: {classeJogador}
             Vida Inicial do Jogador: {vidaBasica}
             Multiplicador de Dano do Jogador: {multiplicadorDano:F1}
             Parabéns pela sua escolha ^^
             """);
        }
    }
}
*/