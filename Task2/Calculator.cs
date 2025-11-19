using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Calculator
    {
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to calculator");

        }
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Multiply(int a, int b = 1)
        {
            return a * b;
        }

    }
    
}
