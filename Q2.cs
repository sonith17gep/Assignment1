using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    internal class Q2
    {
        static int[] CreateArray()
        {
            Console.WriteLine("Enter Length of Array");
            int length = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[length];
            return array;
        }
        static int[] PopulateArray(int[] array)
        {
            int length = array.Length;
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine("Enter Element");
                array[i] = Convert.ToInt32(Console.ReadLine());
            }
            return array;
        }
        static Dictionary<int,double> Root(int[] arr)
        {
            int length = arr.Length;
            Dictionary<int,double> roots = new Dictionary<int,double>();
            for (int i = 0; i < length; i++)
            {
                roots.Add(arr[i], Math.Sqrt(arr[i]));
            }
            return roots;
        }
        static void Print(Dictionary<int,double> roots)
        {
            foreach(var i in roots)
            {
                Console.WriteLine($"Number {i.Key} Root {i.Value}"); 
            }
        }
        static void Main(string[] args)
        {
            var arr = CreateArray();
            arr = PopulateArray(arr);
            Dictionary<int, double> roots = Root(arr);
            Print(roots);
        }
    }
}
