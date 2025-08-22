using System;

class Program
{
    static void Main()
    {
        double[] notas = new double[5];
        double soma = 0;

        // Leitura das notas
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Digite a nota " + (i + 1) + ": ");
            notas[i] = double.Parse(Console.ReadLine());
            soma += notas[i]; // vai acumulando a soma
        }

        // Cálculo da média
        double media = soma / 5;

        // Resultado
        Console.WriteLine("\nA média das notas é: " + media);
    }
}
