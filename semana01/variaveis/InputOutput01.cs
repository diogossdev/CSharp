/*
using System;

namespace inputsoutputs;

public class Program
{
    public static void Main()
    {
        //Aplicação a partir daqui.

        // output do C# Console.WriteLine() para imprimir uma linha de saída no console
        Console.WriteLine("Digite um número qualquer: ");

        //input do C# Console.ReadLine() para ler uma linha de entrada do usuário
        int numero = int.Parse(Console.ReadLine());

        Console.WriteLine($"O número digitado foi: {numero}");

        Console.Write("Olá, ");
        Console.WriteLine("Mundo!"); // Ele não pula linha, apenas escreve na mesma linha

        Console.WriteLine("Olá, Mundo!"); // Ele pula linha, escreve na mesma linha e pula para a próxima linha

        // Testando se o C# 14.0 permite escrever multiplas linhas com o Console.WriteLine()
        // ele identa de forma automática, o que o torna preferível para escrever multiplas linhas de texto no console.
        Console.WriteLine("""
         Testando Se
         O C# 14.0
         Permite escrever
         Multiplas linhas.
         """);

        // Outra alternativa para escrever multiplas linhas com o Console.WriteLine()
        // isso se chama 
        Console.WriteLine($@"
         Testando agora
         Usando o $@ para escrever multiplas linhas
         e pegando variáveis dentro do texto.
         {numero} é o número digitado pelo usuário.
         ");

        Console.ReadKey();

    }
}
*/