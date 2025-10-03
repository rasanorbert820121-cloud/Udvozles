using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udvozles
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Név: ");
            string nev = Console.ReadLine();
            Console.WriteLine($"Szervusz,{nev}");
            Console.ReadKey();
        }
    }
}
