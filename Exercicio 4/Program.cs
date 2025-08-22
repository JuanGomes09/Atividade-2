using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[3];

        // Leitura dos 3 números
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Digite o número da posição " + i + ": ");
            vetor[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nValores dobrados:");
        // Exibe o dobro de cada elemento
        for (int i = 0; i < 3; i++)
        {
            int dobro = vetor[i] * 2;
            Console.WriteLine("Dobro de vetor[" + i + "] = " + dobro);
        }
    }
}
