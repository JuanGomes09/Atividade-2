using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[3];

        // Leitura dos nomes
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Digite o nome " + (i + 1) + ": ");
            nomes[i] = Console.ReadLine();
        }

        // Exibir os três nomes juntos em uma frase
        Console.WriteLine("\nOs nomes digitados foram: "
                          + nomes[0] + ", "
                          + nomes[1] + " e "
                          + nomes[2] + ".");
    }
}
