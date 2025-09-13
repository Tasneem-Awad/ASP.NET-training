using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num=Console.ReadLine();
            for (int i = 1; i <7; i += 2)
            {
                for (int j = 1; j<=i; j += 2) {
                    Console.WriteLine("*");
                }
                Console.WriteLine("\n");

            }
            /*int rows = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine("\n");
            }*/

        }
    }
}
