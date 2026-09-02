using System;

namespace AppCalc
{
    public class Stopwatch
    {
        public static void Start()
        {
            var time = 10;
            var currentTime = 0;

            while (currentTime != time)
            {
                currentTime++;
            }
        }
    }
}