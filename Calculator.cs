using System;
using System.Diagnostics;

namespace AppCalc
{
    public class Calculator 
    {
       public static void Soma()
        {
            Console.WriteLine("Digite o primeiro número: ");
            var num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número: ");
            var num2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = num1 + num2;
            Console.WriteLine($"O resultado da soma é: {result}");
            
            Console.ReadKey();
        
        }

        public static void Subtracao()
        {
            Console.WriteLine("Digite o primeiro número: ");
            var num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número: ");
            var num2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = num1 - num2;
            Console.WriteLine($"O resultado da subtração é: {result}");
        }
        
        public static void Multiplicacao()
        {
            Console.WriteLine("Digite o primeiro número: ");
            var num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número: ");
            var num2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = num1 * num2;
            Console.WriteLine($"O resultado da multiplicação é: {result}");
        }

        public static void Divisao()
        {
            Console.WriteLine("Digite o primeiro número: ");
            var num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o segundo número: ");
            var num2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = num1 / num2;
            Console.WriteLine($"O resultado da divisão é: {result}");
        }

        public static void Potencia()
        {
            Console.WriteLine("Digite o número base: ");
            var num1 = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o expoente: ");
            var num2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = Math.Pow(num1, num2);
            Console.WriteLine($"O resultado da potência é: {result}");
        }

        public static void RaizQuadrada()
        {
            Console.WriteLine("Digite o número: ");
            var num1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var result = Math.Sqrt(num1);
            Console.WriteLine($"O resultado da raiz quadrada é: {result}");
        }

        public static void TeoremaDePitagoras()
        {
            Console.WriteLine("Digite o valor do cateto oposto: ");
            var catetoOposto = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o valor do cateto adjacente: ");
            var catetoAdjacente = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            var hipotenusa = Math.Sqrt(Math.Pow(catetoOposto, 2) + Math.Pow(catetoAdjacente, 2));
            Console.WriteLine($"O valor da hipotenusa é: {hipotenusa}");
        }
    }
}