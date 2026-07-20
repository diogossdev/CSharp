using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoDidi;

public class Jogador_Teste
{
    //campos privados
    private int _nivelAtual = 1;
    private int _pontosDeVida = 100;

    //propriedades
    public string Nome { get; set; } = "";
    public int Nivel
    {
        get
        {
            return _nivelAtual;
        }
        set
        {
            if (value <= 1) //value acaba sendo o valor que o usuário está colocando
            {
                _nivelAtual = 1;
            }
            else
            {
                _nivelAtual = value;
            }
        }
    }

    public int PontosVida
    {
        get
        {
            return _pontosDeVida;
        }
        set
        {
            if (value <= 0)
            {
                _pontosDeVida = 0;
            }
            else
            {
                _pontosDeVida = value;
            }

        }
    }

    //métodos 
    public void Curar()
    {
        PontosVida += 20;
        Console.WriteLine($"O jogador {Nome} usou uma poção! Vida atual: {PontosVida}");
    }
}
