
using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[3];

        // Leitura dos valores
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Digite o valor da posição " + i + ": ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        // Impressão separada
        Console.WriteLine("\nValores armazenados:");
        Console.WriteLine("vetor[0] = " + vetor[0]);
        Console.WriteLine("vetor[1] = " + vetor[1]);
        Console.WriteLine("vetor[2] = " + vetor[2]);
    }
}
