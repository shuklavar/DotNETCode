using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethodDemo
{
    static class MyDemo
    {
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }

        public static bool IsOdd(this int number)
        {
            return number % 2 != 0;
        }

        public static bool IsPositive(this int number)
        {
            return number > 0;
        }

        public static bool IsNegative(this int number)
        {
            return number < 0;
        }

        public static bool IsZero(this int number)
        {
            return number == 0;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 5;

            Console.WriteLine($"{num} IsEven     : {num.IsEven()}");
            Console.WriteLine($"{num} IsOdd      : {num.IsOdd()}");
            Console.WriteLine($"{num} IsPositive : {num.IsPositive()}");
            Console.WriteLine($"{num} IsNegative : {num.IsNegative()}");
            Console.WriteLine($"{num} IsZero     : {num.IsZero()}");
            Console.ReadLine();  


        }
    }
}
