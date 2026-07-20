namespace ProjetoDidi;

public class Jogador
{
    //Atributos
    public string Nome { get; private set; }
    public double Ouro { get; private set; }
    public Item ItemAtual { get; private set; }

    //Construtor
    public Jogador(string nome, double ouro)
    {
        Nome = nome;

        if (ouro < 0)
        {
            Ouro = 0;
        }
        else
        {
            Ouro = ouro;
        }
    }

    //Método para comprar Item
    public bool ComprarItem(Item itemDesejado)
    {
        if (itemDesejado.Preco > Ouro)
        {
            return false;
        }
        else
        {
            ItemAtual = itemDesejado;
            Ouro -= itemDesejado.Preco;
            return true;
        }
    }

    //Método especial string
    public override string ToString()
    {
        string nomeItem = "Nenhum";
        if (ItemAtual != null)
        {
            nomeItem = ItemAtual.Nome;
        }
        return $"""
            [JOGADOR]
            Nome: {Nome}
            Ouro: {Ouro}
            Item Atual: {nomeItem}
            """;
    }
}


