using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elagazasok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Első feladat
            Console.WriteLine("Első feladat:");
            Console.Write("Adjon meg egy számot: ");
            int szam = int.Parse(Console.ReadLine());

            if (szam % 2 == 0)
            {
                Console.WriteLine("A szám páros");
            }
            else
            {
                Console.WriteLine("A szám páratlan");
            }

            //Második feladat
            Console.WriteLine("Második feladat:");
            Console.Write("Adjon meg egy számot: ");
            int szam1 = int.Parse(Console.ReadLine());

            if (szam1 < 0)
            {
                Console.WriteLine("A szám negatív");
            }

            else if (szam1 > 0)
            {
                Console.WriteLine("A szám pozitív");

            }
            else {
                Console.WriteLine("A szám nulla");
            }

                    
        }
    }
}
