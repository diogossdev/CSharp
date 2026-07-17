/*
//A partir de agora com meus estudos de POO, esse arquivo será apenas de execução

namespace ProjetoDidi;

public class Program
{
    public static void Main()
    {
        //Aqui é onde eu faço o gerenciamento de objetos e instâncias
        Jogador diogo = new Jogador();

        //testando get e set
        diogo.Nivel = -10;
        diogo.PontosVida = -900;

        Console.WriteLine($"""
            Exibindo dados do Jogador:
            Nome: {diogo.Nome}
            Nível: {diogo.Nivel}
            Pontos de Vida: {diogo.PontosVida}

            """);

        diogo.Curar();
        Console.WriteLine($"""

            O jogador recebeu mais 20 pontos de vida!!
            Atualizando dados do Jogador:
            Nome: {diogo.Nome}
            Nível: {diogo.Nivel}
            Pontos de Vida: {diogo.PontosVida}
            """);
    }
}
*/