using System;

namespace ProjetoDidi;

public class Arma
{
    private int _danoBase = 0;
    public string Nome { get; set; } = string.Empty;
    public int DanoBase
    {
        get
        {
            return _danoBase;
        }

        set
        {
            if (value < 0)
            {
                _danoBase = 0;
            }
            else
            {
                _danoBase = value;
            }
        }
    }


}
