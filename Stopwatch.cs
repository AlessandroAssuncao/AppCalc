using System;

namespace AppCalc
{
    public class Stopwatch
    {
        public static void Selection()
        {

            var data = Console.ReadLine()!.ToLower();
            var type = char.Parse(data.Substring(data.Length - 1, 1));
            var time = int.Parse(data.Substring(0, data.Length - 1));
            var multiplier = 1;


            if (type == 'm')
            {
                multiplier = 60;
            }
            if (type == 'h')
            {
                multiplier = 3600;
            }
            
            if (time == 0)
               System.Environment.Exit(0);

            Start(time * multiplier);
        }

        public static void Start(int time)
            
        {
            var currentTime = 0;

            while (currentTime != time)
            {   
                Console.Clear();
                currentTime++;
                Console.WriteLine($"Tempo atual: {currentTime} segundos");
                Thread.Sleep(1000);
            }

            Console.Clear();
            Console.WriteLine("Cronômetro finalizado!");
            Thread.Sleep(3000);

            Program.MenuStopwatch();
            
        }
    }
}