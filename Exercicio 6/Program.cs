using System;

class Program
{
    static void Main()
    {
        int[,] matriz = new int[2, 2];

        // Leitura dos valores da matriz
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
            {
                Console.Write("Digite o valor da posição [" + i + "," + j + "]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }  
        // Exibição dos valores individualmente
        Console.WriteLine("\nElementos da matriz 2x2:");
        for (int i = 0; i < 2; i++)
        for (int j = 0; j < 2; j++)
            
       Console.WriteLine("matriz[" + i + "," + j + "] = " + matriz[i, j]);
            
        
    }
}
