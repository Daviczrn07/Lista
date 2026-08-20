using System;
using System.Collections.Generic;

namespace Lista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> L1 = new List<int> { 6, 7, 10, 8 };
            List<int> L2 = new List<int> { 9, 6, 10, 7 };

            List<int> L3 = L1;
            L3.AddRange(L2);

            L3.Sort();
            Console.WriteLine("Ordem crescente: " + string.Join(", ", L3));

            L3.Reverse();
            Console.WriteLine("Ordem decrescente: " + string.Join(", ", L3));
        }
    }
}
