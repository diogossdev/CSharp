using System;

namespace ProjetoDidi;

internal class DesafioJogadorArma
{
    //método que fará tudo
    public static void Iniciar()
    {
        Heroi heroi = new Heroi();
        heroi.NomeHeroi = "Artorias";

        Arma espadaFerro = new Arma();
        espadaFerro.Nome = "Espada de Ferro";
        espadaFerro.DanoBase = 15;

        Arma arcoElfico = new Arma();
        arcoElfico.Nome = "Arco Élfico";
        arcoElfico.DanoBase = 25;

        Console.WriteLine($"\nO herói {heroi.NomeHeroi} atacou desarmado! Ele deu {heroi.Atacar()} pontos de dano.\n");

        heroi.EquiparArma(espadaFerro);
        Console.WriteLine($"\nO herói {heroi.NomeHeroi} agora atacou com a {heroi.ArmaEquipada.Nome}! Ele deu {heroi.Atacar()} pontos de dano.\n");

        heroi.EquiparArma(arcoElfico);
        Console.WriteLine($"\nO herói {heroi.NomeHeroi} por fim atacou com o {heroi.ArmaEquipada.Nome}! Ele deu {heroi.Atacar()} pontos de dano. Ele derrotou o oponente!\n");

        //testando bug
        Arma armaBugada = new Arma();
        armaBugada.Nome = "Arma Hackeada";
        armaBugada.DanoBase = -500;

        heroi.EquiparArma(armaBugada);

        Console.WriteLine($"\nO herói {heroi.NomeHeroi} achou a {heroi.ArmaEquipada.Nome}! Ele tentou atacar e... deu {heroi.Atacar()} pontos de dano.\n");

        Console.WriteLine("Fim do Programa...");
    }
}
