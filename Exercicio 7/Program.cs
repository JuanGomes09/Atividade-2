using System;

class Program
{
    static void Main()
    {
        int[,] matriz = new int[2, 2];
        int soma = 0;

        Console.WriteLine("Digite os elementos da matriz 2x2:");

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"Elemento [{i},{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
                soma += matriz[i, j];
            }
        }

        Console.WriteLine("\nMatriz digitada:");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"\nSoma de todos os elementos = {soma}");
    }
}
