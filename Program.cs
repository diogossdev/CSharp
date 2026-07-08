using System;

namespace OperadoresAritmeticos;

public class Program
{
    public static void Main()
    {
        // Declaração de Variáveis
        int a = 10;
        int b = 3;
        // Operações Aritméticas
        int soma = a + b; // Soma
        int subtracao = a - b; // Subtração
        int multiplicacao = a * b; // Multiplicação
        double divisao = (double)a / b; // Divisão
        int divisaoInteira = (int)a / b; // Divisão Inteira
        int modulo = a % b; // Módulo

        // Mostrando os resultados
        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Subtração: {subtracao}");
        Console.WriteLine($"Multiplicação: {multiplicacao}");
        Console.WriteLine($"Divisão: {divisao}");
        Console.WriteLine($"Divisão Inteira: {divisaoInteira}");
        Console.WriteLine($"Módulo: {modulo}");
        Console.ReadKey();
    }
}