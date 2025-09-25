using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ciklusok2
{
    class Program
    {
        static void Main(string[] args)
        {
            //1.feladat
            Console.WriteLine("Kérlek adj meg egy számot: ");
            int szam1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Kérlek adj meg egy számot: ");
            int szam2 = int.Parse(Console.ReadLine());
            int szam3 = 0;
            if (szam1 > szam2)
            {
                szam3 = (szam1 - szam2) - 1;
                Console.WriteLine($"A két szám között {szam3} szám van");
            }
            else if (szam1 < szam2)
            {
                szam3 = (szam2 - szam1) - 1;
                Console.WriteLine($"A két szám között {szam3} szám van");
            }
            else
            {
                Console.WriteLine("A két szám egyenlő");
            }
            //2.feladat
                List<int> szamok = new List<int>();
                while (true)
                {
                    Console.Write("Adj meg egy számot: ");
                    int nulla = int.Parse(Console.ReadLine());
                    if (nulla == 0) break;
                    szamok.Add(nulla);
                }

                if (szamok.Count > 0)
                {
                    var legtobb = szamok
                        .GroupBy(x => x)
                        .OrderByDescending(g => g.Count())
                        .First();
                    Console.WriteLine($"A legtöbbször megadott szám: {legtobb.Key}, ennyiszer: {legtobb.Count()}");
                }
                else
                {
                    Console.WriteLine("Nem adtál meg számot.");
                }
            //3.feladat
            List<int> paros = new List<int>();
            List<int> paratlan = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"{i + 1}. szám: ");
                int n = int.Parse(Console.ReadLine());
                if (n % 2 == 0) paros.Add(n);
                else paratlan.Add(n);
            }

            Console.WriteLine("Páros számok: " + string.Join(", ", paros));
            Console.WriteLine($"Összesen: {paros.Count}");
            Console.WriteLine("Páratlan számok: " + string.Join(", ", paratlan));
            Console.WriteLine($"Összesen: {paratlan.Count}");
            //4.feladat
            int hosszabbak = 0;
            while (true)
            {
                Console.Write("Adj meg egy szót (vége = kilépés): ");
                string szo = Console.ReadLine();
                if (szo == "vége") break;
                if (szo.Length > 5) hosszabbak++;
            }
            Console.WriteLine($"{hosszabbak} darab 5 karakternél hosszabb szót adtál meg.");
            //5.feladat
            List<int> jegyek = new List<int>();

            while (true)
            {
                Console.Write("Adj meg egy osztályzatot (1-5): ");
                int n = int.Parse(Console.ReadLine());

                if (n == -1)
                    break;

                if (n >= 1 && n <= 5)
                {
                    jegyek.Add(n);
                }
                else
                {
                    Console.WriteLine("Csak 1 és 5 közötti osztályzat adható meg!");
                }
            }

            if (jegyek.Count > 0)
            {
                double atlag = jegyek.Average();
                Console.WriteLine($"\nÁtlag: {Math.Round(atlag)}"); 

                for (int i = 1; i <= 5; i++)
                {
                    int db = jegyek.Count(x => x == i);
                    Console.WriteLine($"{i}-es: {db} db");
                }
            }
            else
            {
                Console.WriteLine("Nem adtál meg osztályzatot.");
            }

        }
        }


    }


