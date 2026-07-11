/*
using System;

namespace LootDrooper;

public class Program
{
    public static void Main()
    {
        // Vou começar a tentar me acostumar com a ideia de fazer as variáveis em inglês para aprendizado.

        //Criando objeto Random
        // dice é dado em inglês (palavra nova)
        Random dice = new Random();

        string itemRarity = "";
        string item = "";

        for (int i = 0; i < 5; i++)
        {
            int value = dice.Next(1, 101);
            int oneOrTwo = dice.Next(1, 3);

            //itens comuns
            if (value >= 1 && value <= 50)
            {
                // item rarity = raridade do item
                itemRarity = "comum";
                switch (oneOrTwo)
                {
                    case 1:
                        item = "Poção de Vida";
                        break;
                    case 2:
                        item = "Flecha de Madeira";
                        break;
                }
            }

            //itens raros
            else if (value <= 85)
            {
                itemRarity = "raro";
                switch (oneOrTwo)
                {
                    case 1:
                        item = "Espada de Aço";
                        break;
                    case 2:
                        item = "Escudo de Bronze";
                        break;
                }
            }

            //itens lendarios
            else
            {
                itemRarity = "lendário";
                switch (oneOrTwo)
                {
                    case 1:
                        item = "Armadura do Dragão";
                        break;
                    case 2:
                        item = "Amuleto do Infinito";
                        break;
                }
            }

            Console.WriteLine($"""
            Sorteio número {i + 1}:
            O número tirado foi {value}.
            Você ganhou o item {item}.
            Este é um item {itemRarity}!

            """);
        }
    }
}
*/