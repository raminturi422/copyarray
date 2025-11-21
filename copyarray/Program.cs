using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace copyarray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of array");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            int[] copy = new int[arr.Length];
            for(int i = 0; i < n; i++)
            {
                copy[i] = arr[i];
            }
            Console.WriteLine("copied array: ");
            foreach(int num in copy)
            {
                Console.WriteLine(num);
            }
        }
    }
}
