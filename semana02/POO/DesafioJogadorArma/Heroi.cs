using System;

namespace ProjetoDidi;

public class Heroi
{
    private int _pontosVida = 100;
    public string NomeHeroi { get; set; } = string.Empty;
    public int PontosVida
    {
        get
        {
            return _pontosVida;
        }

        set
        {
            if (value <= 0)
            {
                _pontosVida = 0;
            }
            else
            {
                _pontosVida -= value;
            }
        }

    }

    public Arma ArmaEquipada { get; set; }

    //Métodos
    public void EquiparArma(Arma novaArma)
    {
        ArmaEquipada = novaArma;
    }

    public int Atacar()
    {
        if (ArmaEquipada == null)
        {
            return 5;
        }
        else
        {
            return ArmaEquipada.DanoBase * 2;
        }
    }
}
