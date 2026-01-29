using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    public class Numbers
    {
        public int x;
        public int y;
        public Numbers(int a, int b)
        {
            x = a; y = b;
        }

    }
    internal class Q1
    {
        public class Numbers
        {
            public int x;
            public int y;
            public Numbers(int a, int b)
            {
                x = a; y = b;
            }

        }
        public static int[] Power(Numbers[] arr)
        {
            int length = arr.Length;
            int[] result = new int[length];
            for(int i=0;i<length;i++)
            {
                result[i] = Convert.ToInt32(Math.Pow(arr[i].x, arr[i].y));
            }
            return result;
        }
        
        static void Main(string[] args)
        {
            Numbers[] numbers =
            [
                new Numbers(3,6),
                new Numbers(4,7),
                new Numbers(7,3),
                new Numbers(2,7),

            ];
            var result = Power(numbers);
            foreach (int i in result)
            {
                Console.WriteLine(i);
            }
        }
    }
}
