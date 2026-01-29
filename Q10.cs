using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    internal class Q10
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>()
            {
                1,2,34,34,57,8,4,6,8,4,57,23,56,56,90
            };
            Console.WriteLine("Enter Number");
            int number = Convert.ToInt32(Console.ReadLine());
            int index = list.IndexOf(number);
            int count = 0;
            if(index == -1)
            {
                Console.WriteLine("Not Found");
            }
            else
            {
                Console.WriteLine("number at indices ");
                while(index != -1)
                {
                    Console.WriteLine(index);
                    count++;
                    index = list.IndexOf(number, index + 1);
                }
                Console.WriteLine("Count: "+count);
            }
        }
    }
}
