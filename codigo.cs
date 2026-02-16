using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            double[] notas = new double[4];
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Digite a nota {i + 1}: ");
                notas[i] = Convert.ToDouble(Console.ReadLine());
            }

            double media = (notas[0] + notas[1] + notas[2] + notas[3]) / 4;

            char conceito;
            if (media >= 9.0) conceito = 'A';
            else if (media >= 7.5) conceito = 'B';
            else if (media >= 6.0) conceito = 'C';
            else if (media >= 4.0) conceito = 'D';
            else conceito = 'E';

            Console.WriteLine($"Conceito: {conceito}");
            Console.ReadKey();



        }
    }
}