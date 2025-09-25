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
            int[] szamolas = new int[6];
            int osszeg = 0;
            int darab = 0;
            int jegy;

            Console.WriteLine("Adj meg osztályzatokat (1-5), -1 a befejezés:");

            while (true)
            {
                jegy = int.Parse(Console.ReadLine());

                if (jegy == -1)
                    break;

                if (jegy < 1 || jegy > 5)
                {
                    Console.WriteLine("Érvénytelen osztályzat! Adj meg 1 és 5 közötti számot.");
                    continue;
                }

                szamolas[jegy]++;
                osszeg += jegy;
                darab++;
            }

            if (darab == 0)
            {
                Console.WriteLine("Nem adtál meg osztályzatot.");
                return;
            }

            double atlag = (double)osszeg / darab;

            Console.WriteLine($"\nÁtlag: {atlag:F2}");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{i}-esből: {szamolas[i]} darab");
            }
            //6.feladat
            Console.Write("Adj meg egy számot (1–10): ");
            int m = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                int eredmeny = m * i;
                if (eredmeny % 3 == 0)
                {
                    Console.WriteLine($"{m} x {i} = {eredmeny}");
                }
                //7.feladat
                for (int k = 0; k < 10; k++)
                {
                    Console.Write($"{k + 1}. szám: ");
                    int l = int.Parse(Console.ReadLine());

                    string tipus = (l >= 0 ? "pozitív" : "negatív");
                    tipus += l % 2 == 0 ? ", páros" : ", páratlan";
                    tipus += l % 3 == 0 ? ", osztható 3-mal" : ", nem osztható 3-mal";

                    Console.WriteLine($"{l}: {tipus}");
                }
                //8.feladat
                while (true)
                {
                    Console.Write("Add meg a jelszót: ");
                    string jelszo1 = Console.ReadLine();
                    Console.Write("Ismételd meg a jelszót: ");
                    string jelszo2 = Console.ReadLine();

                    if (jelszo1 == jelszo2)
                    {
                        Console.Write("Adj meg egy szöveget: ");
                        string szoveg = Console.ReadLine();
                        char[] tomb = szoveg.ToCharArray();
                        Array.Reverse(tomb);
                        Console.WriteLine("Visszafelé: " + new string(tomb));
                        break;
                    }
                    else
                    {
                        Console.WriteLine("A jelszavak nem egyeznek, próbáld újra!");
                    }
                    //9.feladat
                    Console.Write("Adj meg egy számot: ");
                    int hatar = int.Parse(Console.ReadLine());
                    int primDB = 0;

                    for (int szam = 2; szam <= hatar; szam++)
                    {
                        bool prim = true;
                        for (int f = 2; f < szam; f++)
                        {
                            if (szam % f == 0)
                            {
                                prim = false;
                                break;
                            }
                        }
                        if (prim) primDB++;
                    }

                    Console.WriteLine($"1 és {hatar} között {primDB} prímszám van.");
                    //10.feladat
                    string[] lehetosegek = { "kő", "papír", "olló" };
                    int jatekosNyert = 0, gepNyert = 0;
                    Random rnd = new Random();

                    for (int kor = 1; kor <= 5; kor++)
                    {
                        Console.Write("Válassz (kő/papír/olló): ");
                        string o = Console.ReadLine();
                        string g = lehetosegek[rnd.Next(3)];
                        Console.WriteLine($"Gép választása: {g}");

                        if (o == g)
                        {
                            Console.WriteLine("Döntetlen.");
                        }
                        else if (
                          (o == "kő" && g == "olló") ||
                          (o == "papír" && g == "kő") ||
                          (o == "olló" && g == "papír"))
                        {
                            Console.WriteLine("Nyertél!");
                            jatekosNyert++;
                        }
                        else
                        {
                            Console.WriteLine("A gép nyert.");
                            gepNyert++;
                        }
                    }

                    Console.WriteLine($"Eredmény: Te {jatekosNyert}, Gép {gepNyert}");
                    if (jatekosNyert > gepNyert) Console.WriteLine("Te nyertél összességében! ");
                    else if (gepNyert > jatekosNyert) Console.WriteLine("A gép nyert. ");
                    else Console.WriteLine("Döntetlen lett!");
                }
            }
        }
    }
}

        
        


    


