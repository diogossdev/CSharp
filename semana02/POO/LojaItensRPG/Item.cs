namespace ProjetoDidi;

public class Item
{
    //Atributos
    public string Nome { get; private set; }
    public double Preco { get; private set; }

    //Criando meu primeiro Construtor em C#
    public Item(string nome, double preco)
    {
        Nome = nome;

        if (preco < 0)
        {
            Preco = 0;
        }
        else
        {
            Preco = preco;
        }
    }

    //Fazendo meu primeiro método especial de conversão de objeto em string
    public override string ToString()
    {
        return $"""
            [ITEM]
            Nome: {Nome}
            Preço: {Preco}
            """;
    }
}
