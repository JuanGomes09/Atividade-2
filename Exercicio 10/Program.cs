using System;

class Program
{
    static void Main()
    {
        int[,] matrizA = new int[2, 2];
        int[,] matrizB = new int[2, 2];
        int[,] matrizSoma = new int[2, 2];

        Console.WriteLine("Digite os elementos da primeira matriz (A):");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"A[{i},{j}]: ");
                matrizA[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nDigite os elementos da segunda matriz (B):");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"B[{i},{j}]: ");
                matrizB[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Calculando a soma
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                matrizSoma[i, j] = matrizA[i, j] + matrizB[i, j];
            }
        }

        Console.WriteLine("\nMatriz Soma (A + B):");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write(matrizSoma[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
