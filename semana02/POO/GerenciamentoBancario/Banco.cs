using System;

namespace ProjetoDidi;

public class Banco
{
    //Atributos
    public double Saldo { get; set; }

    //Métodos
    public bool Depositar(double valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
            return true;
        }
        return false;
    }

    public bool Sacar(double valor)
    {
        if (valor <= 0)
        {
            return false;
        }
        else if (Saldo < valor)
        {
            return false;
        }
        else
        {
            Saldo -= valor;
            return true;
        }
    }
}
