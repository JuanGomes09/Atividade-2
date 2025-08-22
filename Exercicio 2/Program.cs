using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[4];
        int soma = 0;

        // Ler os 4 valores
        for (int i = 0; i < 4; i++)
        {
            Console.Write("Digite o valor da posição " + i + ": ");
            vetor[i] = int.Parse(Console.ReadLine());
            soma += vetor[i]; // já vai somando
        }

        // Mostrar o resultado
        Console.WriteLine("\nA soma dos valores é: " + soma);
    }
}
