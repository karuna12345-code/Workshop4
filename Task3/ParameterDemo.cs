using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // Method 2: Assign full name using out
        public void GetFullName(out string fullname)
        {
            fullname = "Karuna Rai";   // Put your full name here
        }

        // Method 3: Sum all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
