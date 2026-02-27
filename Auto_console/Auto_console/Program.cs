using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Auto_console
{
    internal class Program
    {

        /*1.Feladat: Olvassa be az autók adatait egy fájlból: Az autók adatai kolcsonzesek.csv fájlban vannak tárolva, ahol minden sor egy autó adatait tartalmazza (pl. "kolcsonzes_szama";"ugyfel";"automarka";"automodell";"napi_dij";"mettol";"meddig")
         * 2. feladat: Írassa ki a kölcsönzések számát: A program számolja meg, hogy hány kölcsönzés történt.
3. feladat: Írassa ki a legdrágább kölcsönzést: A program keresse meg és jelenítse meg a legdrágább kölcsönzést, azaz azt, amelyik a legmagasabb kölcsonzési díjat eredményezett. (A kölcsönzési díj a napi díj és a kölcsönzés időtartamának szorzata.)
4. feladat: Írassa ki a legnépszerűbb autómárkát: A program határozza meg, hogy melyik autómárka volt a legnépszerűbb a kölcsönzések során. Mely autómárkát kölcsönözték a legtöbbször?
5. feladat:Melyik ügyfél kölcsönözte a legtöbb autót?: A program határozza meg, hogy melyik ügyfél kölcsönözte a legtöbb autót, és jelenítse meg az ügyfél nevét és a kölcsönzések számát.
6. feladat:Írassa ki a kölcsönzések átlagos időtartamát: A program számolja ki, hogy átlagosan mennyi ideig tartott egy kölcsönzés.
7. feladat:Írassa ki a kölcsönzések összesített díját: A program számolja ki, hogy összesen mennyi pénzt fizettek a kölcsönzésekért.
8. feladat:Írassa ki, hogy 2025. év decemberében hány kölcsönzés történt: A program számolja meg, hogy 2025. decemberében hány kölcsönzés történt.
9. feladat:adott kölcsönző kölcsönzéseinek listázása: A program kérjen be egy ügyfél nevet, és jelenítse meg az adott ügyfél összes kölcsönzését, beleértve az autó márkáját, modelljét, a kölcsönzés időtartamát és a fizetendő díjat.
10. feladat:Kölcsönző adatainak mentása fájlba: Az előző művelet után, és mentse el az adott ügyfél összes kölcsönzését egy új fájlba, amelynek neve az ügyfél nevéből származik (pl. "ugyfel_neve_kolcsonzesei.csv").*/
        static void Main(string[] args)
        {
            List<Beolvasas> kolcsonzesek = new List<Beolvasas>();

            Feladat1(kolcsonzesek);
            Feladat2(kolcsonzesek);
            Feladat3(kolcsonzesek);
            Feladat4(kolcsonzesek);
            Feladat5(kolcsonzesek);
            Feladat6(kolcsonzesek);
            Feladat7(kolcsonzesek);
            Feladat8(kolcsonzesek);
            string ugyfelNev = Feladat9(kolcsonzesek); 
            Feladat10(kolcsonzesek, ugyfelNev);          
            Console.ReadKey();
        }

        static void Feladat1(List<Beolvasas> kolcsonzesek)
        {
            string filePath = "kolcsonzesek.csv";
            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string headerLine = reader.ReadLine();
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        string[] parts = line.Split(';').Select(p => p.Trim('"')).ToArray();
                        if (parts.Length == 8)
                        {
                            int kolcsonzes_szama = int.Parse(parts[0]);
                            string ugyfel = parts[1];
                            string rendszam = parts[2];
                            string automarka = parts[3];
                            string automodell = parts[4];
                            int napi_dij = int.Parse(parts[5]);
                            DateTime mettol = DateTime.Parse(parts[6]);
                            DateTime meddig = DateTime.Parse(parts[7]);
                            Beolvasas kolcsonzes = new Beolvasas(kolcsonzes_szama, ugyfel, rendszam, automarka, automodell, napi_dij, mettol, meddig);
                            kolcsonzesek.Add(kolcsonzes);
                        }
                    }
                }
                Console.WriteLine("1.Feladat: Adatok sikeresen beolvasva a fájlból.");
            }

            else
            {
                Console.WriteLine($"1.Feladat: A fájl nem található: {filePath}");
            }
        }
        static void Feladat2(List<Beolvasas> kolcsonzesek)
        {
            Console.WriteLine($"2. feladat: Kölcsönzések száma: {kolcsonzesek.Count}");
        }

        static void Feladat3(List<Beolvasas> kolcsonzesek)
        {
            var legdragabb = kolcsonzesek.OrderByDescending(k => k.TeljesDij).FirstOrDefault();
            if (legdragabb != null)
            {
                Console.WriteLine($"3. feladat: Legdrágább kölcsönzés: {legdragabb.Ugyfel} - {legdragabb.Automarka} {legdragabb.Automodell} - Díj: {legdragabb.TeljesDij} Ft");
            }
        }

        static void Feladat4(List<Beolvasas> kolcsonzesek)
        {
            var legnepszerubb = kolcsonzesek.GroupBy(k => k.Automarka).OrderByDescending(g => g.Count()).FirstOrDefault();
            if (legnepszerubb != null)
            {
                Console.WriteLine($"4. feladat: Legnépszerűbb autómárka: {legnepszerubb.Key} - Kölcsönzések száma: {legnepszerubb.Count()}");
            }
        }

        static void Feladat5(List<Beolvasas> kolcsonzesek)
        {
            var legtobbKolcsonzes = kolcsonzesek.GroupBy(k => k.Ugyfel).OrderByDescending(g => g.Count()).FirstOrDefault();
            if (legtobbKolcsonzes != null)
            {
                Console.WriteLine($"5. feladat: Legtöbb autót kölcsönző ügyfél: {legtobbKolcsonzes.Key} - Kölcsönzések száma: {legtobbKolcsonzes.Count()}");
            }
        }

        static void Feladat6(List<Beolvasas> kolcsonzesek)
        {
            var atlagIdotartam = kolcsonzesek.Average(k => k.Idotartam);
            Console.WriteLine($"6. feladat: Kölcsönzések átlagos időtartama: {atlagIdotartam:F2} nap");
        }

        static void Feladat7(List<Beolvasas> kolcsonzesek)
        {
            var osszesitettDij = kolcsonzesek.Sum(k => k.TeljesDij);
            Console.WriteLine($"7. feladat: Kölcsönzések összesített díja: {osszesitettDij} Ft");
        }

        static void Feladat8(List<Beolvasas> kolcsonzesek)
        {
            var decemberiKolcsonzesek = kolcsonzesek.Count(k => k.Mettol.Month == 12 && k.Mettol.Year == 2025);
            Console.WriteLine($"8. feladat: 2025. decemberében történt kölcsönzések száma: {decemberiKolcsonzesek}");
        }

        static string Feladat9(List<Beolvasas> kolcsonzesek)
        {
            Console.Write("9. feladat: Kérem adja meg az ügyfél nevét: ");
            string ugyfelNev = Console.ReadLine();

            var ugyfelKolcsonzesek = kolcsonzesek
                .Where(k => k.Ugyfel.Equals(ugyfelNev, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (ugyfelKolcsonzesek.Count > 0)
            {
                Console.WriteLine($"Kölcsönzések listája: {ugyfelNev}");
                foreach (var kolcsonzes in ugyfelKolcsonzesek)
                {
                    Console.WriteLine($"{kolcsonzes.Automarka} {kolcsonzes.Automodell} - Időtartam: {kolcsonzes.Idotartam} nap - Díj: {kolcsonzes.TeljesDij} Ft");
                }
            }
            else
            {
                Console.WriteLine("Nincs ilyen ügyfél.");
            }

            return ugyfelNev;
        }

        static void Feladat10(List<Beolvasas> kolcsonzesek, string ugyfelNev)
        {
            var ugyfelKolcsonzesek = kolcsonzesek
                .Where(k => k.Ugyfel.Equals(ugyfelNev, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (ugyfelKolcsonzesek.Count > 0)
            {
                string fajlNev = ugyfelNev.ToLower().Replace(" ", "_") + "_kolcsonzesei.csv";

                using (StreamWriter writer = new StreamWriter(fajlNev))
                {
                    writer.WriteLine("Automarka,Automodell,Idotartam,Dij");
                    foreach (var kolcsonzes in ugyfelKolcsonzesek)
                    {
                        writer.WriteLine($"{kolcsonzes.Automarka},{kolcsonzes.Automodell},{kolcsonzes.Idotartam},{kolcsonzes.TeljesDij}");
                    }
                }

                Console.WriteLine($"Mentés kész: {fajlNev}");
            }
        }
    }
}
