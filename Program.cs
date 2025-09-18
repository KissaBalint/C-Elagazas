using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Elagazasok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Első feladat
            Console.WriteLine("Első feladat");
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

            Console.WriteLine("--------------------------------------");

            //Második feladat
            Console.WriteLine("Második feladat");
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

            Console.WriteLine("--------------------------------------");

            //Harmadik feladat
            Console.WriteLine("Harmadik feladat");
            Console.Write("Adja meg egy hónap számát: "); 
            int honap = int.Parse(Console.ReadLine());

            if (honap == 12 || honap == 1 || honap == 2)
            {
                Console.WriteLine("Tél");
            }
            else if (honap == 3 || honap == 4 || honap == 5)
            {
                Console.WriteLine("Tavasz");
            }
            else if (honap == 6 || honap == 7 || honap == 8) {
                Console.WriteLine("Nyár");
            }
            else
            {
                Console.WriteLine("Ősz");
            }

            Console.WriteLine("--------------------------------------");

            //Negyedik feladat
            Console.WriteLine("Negyedik feladat");
            Console.Write("Adjon meg egy életkort: ");
            int eletkor = int.Parse(Console.ReadLine());

            if (eletkor < 18) {
                Console.WriteLine("Nem szavazhat");
            }
            else
            {
                Console.WriteLine("Szavazhat");
            }

            Console.WriteLine("--------------------------------------");

            //Ötödik feladat
            Console.WriteLine("Ötödik feladat");
            Console.Write("Adjon meg egy jegyet (1-5): ");
            int jegy = int.Parse(Console.ReadLine());

            if (jegy == 5)
            {
                Console.WriteLine("Jeles");
            }
            else if (jegy == 4) 
            {
                Console.WriteLine("Jó");
            }
            else if (jegy == 3) 
            {
                Console.WriteLine("Elégséges");
            }
            else
            {
                Console.WriteLine("Elégtelen");
            }

            Console.WriteLine("--------------------------------------");

            //Hatodik feladat
            Console.WriteLine("Hatodik feladat");
            Console.Write("Adjon meg egy számot: ");
            int megadott = 2;
            int talalos =int.Parse(Console.ReadLine());
            if (talalos == megadott)
            {
                Console.WriteLine("Kitaláltad");
            }
            else
            {
                Console.WriteLine("Nem találtad ki");
            }

            Console.WriteLine("--------------------------------------");

            //Hetedik feladat
            Console.WriteLine("Hetedik feladat");
            Console.Write("Adjon meg egy számot:");
            int parpart = int.Parse(Console.ReadLine());

            if (parpart % 2 == 0 && parpart > 0)
            {
                Console.WriteLine("A szám páros is és pozitív is.");
            }
            else
            {
                Console.WriteLine("Nem páros vagy nem pozitív.");
            }

            Console.WriteLine("--------------------------------------");

            //Nyolcadik feladat

            Console.WriteLine("Nyolcadik feladat");
            Console.Write("Adjon meg egy karaktert: ");
            char karakter = char.Parse(Console.ReadLine());
            if (char.IsLetter(karakter)) 
            {
                Console.WriteLine("Ez egy betű");
            }
            else
            {   
                Console.WriteLine("Ez egy szám");
            }

            Console.WriteLine("--------------------------------------");

            //Kilencedik feladat
            Console.WriteLine("Hetedik feladat");
            Console.Write("Adja meg a jelszót: ");

            var jelszo = "titok123";
            var kertjelszo = Console.ReadLine();

            if (kertjelszo == jelszo)
            {
                Console.WriteLine("Belépés engedélyezve");
            }
            else
            {
                Console.WriteLine("Belépés megtagadva");
            }

            Console.WriteLine("--------------------------------------");

            //Tizedik feladat
            Console.WriteLine("Tizedik feladat");
            Console.Write("Adja meg az első számot: ");
            int szam_1 = int.Parse(Console.ReadLine());
            Console.Write("Adja meg az második számot: ");
            int szam_2 = int.Parse(Console.ReadLine());
            Console.Write("Adja meg az harmadik számot: ");
            int szam_3 = int.Parse(Console.ReadLine());

            if (szam_1 > szam_2 && szam_1 > szam_3) 
            {
                Console.WriteLine($"{szam_1} a legnagyobb");
            }

            else if (szam_2 > szam_1 && szam_2 > szam_3){
                Console.WriteLine($"{szam_2} a legnagyobb");
            }
            else
            {
                Console.WriteLine($"{szam_3} a legnagyobb");
            }






        }
    }
}
