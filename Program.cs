using System;

namespace AppCalc
{
     class Program
    {
        static void Main(string[] args)
        {
            MenuPrincipal();
        }

        public static void MenuPrincipal()
        {
            Console.WriteLine("Escolha a função que deseja utilizar: ");
            Console.WriteLine("");
            Console.WriteLine("1 - Calculadora");
            Console.WriteLine("2 - Cronômetro");
            Console.WriteLine("3 - Editor");
            Console.WriteLine("4 - Sair");
            Console.WriteLine("----------------------------------");

            var choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case 1:
                    MenuCalculator();
                    break;
                case 2:
                    MenuStopwatch();
                    break;
                case 3:
                    MenuTextEditor();
                    break;
                case 4:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    MenuPrincipal();
                    break;
            }
        }

        public static void MenuCalculator()
        {
            Console.WriteLine("Escolha uma operação: ");
            Console.WriteLine("");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Potência");
            Console.WriteLine("6 - Raiz Quadrada");
            Console.WriteLine("7 - Teorema de Pitágoras");
            Console.WriteLine("8 - Sair");

            Console.WriteLine("----------------------------------");

            var choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {

                case 1:
                    Calculator.Soma();
                    MenuCalculator();
                    break;
                case 2:
                    Calculator.Subtracao();
                    MenuCalculator();
                    break;
                case 3:
                    Calculator.Multiplicacao();
                    MenuCalculator();
                    break;
                case 4:
                    Calculator.Divisao();
                    MenuCalculator();
                    break;
                case 5:
                    Calculator.Potencia();
                    MenuCalculator();
                    break;
                case 6:
                    Calculator.RaizQuadrada();
                    MenuCalculator  ();
                    break;
                case 7:
                    Calculator.TeoremaDePitagoras();
                    MenuCalculator();
                    break;
                case 8:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    MenuCalculator  ();
                    break;
            }
        }

         public static void MenuStopwatch()
        {
            Console.Clear();
            Console.WriteLine("S = Segundos");
            Console.WriteLine("M = Minutos");
            Console.WriteLine("H = Horas");
            Console.WriteLine("0 = Voltar ao menu principal");
            Console.WriteLine("Quanto tempo deseja contar: ");
            Console.WriteLine("Exemplo: 10s = 10 segundos, 5m = 5 minutos, 1h = 1 hora");
            Console.WriteLine("----------------------------------");

            Stopwatch.Selection();

        }

        public static void MenuTextEditor()
        {
            Console.Clear();
            Console.WriteLine("O que você deseja fazer?");
            Console.WriteLine("1 - Abrir um arquivo");
            Console.WriteLine("2 - Criar um novo arquivo");
            Console.WriteLine("0 - Sair");
            short option = short.Parse(Console.ReadLine());

            switch (option)
            {
                case 0: System.Environment.Exit(0); break;
                case 1: TextEditor.Open(); break;
                case 2: TextEditor.Create(); break;
                default:
                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    break;
            }

            MenuTextEditor ();
        }
    }
}
