using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

namespace SM_gokart
{
    class Program
    {
        class Versenyzo
        {
            public string Vezeteknev { get; set; }
            public string Keresztnev { get; set; }
            public DateTime Szulido { get; set; }
            public bool Elmult18 { get; set; }
            public string Azon { get; set; }
            public string Email { get; set; }
            public List<DateTime> Foglalasok { get; set; } = new List<DateTime>();

            public Versenyzo(string vnev, string knev)
            {
                Random rnd = new Random();
                var year = rnd.Next(1950, 2010);
                var month = rnd.Next(1, 13);
                var day = rnd.Next(1, DateTime.DaysInMonth(year, month) + 1);

                Vezeteknev = vnev;
                Keresztnev = knev;
                Szulido = new DateTime(year, month, day);
                Elmult18 = DateTime.Now.Year - year >= 18;

                string vnevNormal = ekezetnelkul(vnev);
                string knevNormal = ekezetnelkul(knev);

                Azon = $"GO-{vnevNormal}{knevNormal}-{year}{month:00}{day:00}";
                Email = $"{vnevNormal.ToLower()}.{knevNormal.ToLower()}@gmail.com";
            }

            private string ekezetnelkul(string name)
            {
                char[] ekezetek = { 'á', 'é', 'í', 'ó', 'ő', 'ú', 'ű' };
                char[] normalak = { 'a', 'e', 'i', 'o', 'o', 'u', 'u' };

                string normalized = name.Replace("'", "").Trim();
                for (int i = 0; i < ekezetek.Length; i++)
                {
                    normalized = normalized.Replace(ekezetek[i], normalak[i]);
                }
                return normalized;
            }
        }

        static void idopontmegjelenites(Dictionary<DateTime, List<Versenyzo>> foglalasok)
        {
            DateTime ma = DateTime.Today;
            DateTime honapvege = new DateTime(ma.Year, ma.Month, DateTime.DaysInMonth(ma.Year, ma.Month));

            Console.WriteLine("Dátum      8-9\t9-10\t10-11\t11-12\t12-13\t13-14\t14-15\t15-16\t16-17\t17-18\t18-19");

            for (DateTime nap = ma; nap <= honapvege; nap = nap.AddDays(1))
            {
                Console.Write($"{nap:yyyy.MM.dd} ");

                for (int ora = 8; ora < 19; ora++)
                {
                    DateTime idopont = new DateTime(nap.Year, nap.Month, nap.Day, ora, 0, 0);
                    int letszam = foglalasok.ContainsKey(idopont) ? foglalasok[idopont].Count : 0;

                    if (letszam > 0)
                        Console.ForegroundColor = ConsoleColor.Red;
                    else
                        Console.ForegroundColor = ConsoleColor.Green;

                    Console.Write("XXXX\t");
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }

        static void versenyzokkiirasa(List<Versenyzo> versenyzok)
        {
            Console.WriteLine($"Összesen: {versenyzok.Count} versenyző\n");

            for (int i = 0; i < versenyzok.Count; i++)
            {
                var v = versenyzok[i];
                Console.WriteLine($"{i + 1,3}. {v.Azon}");
                Console.WriteLine($"     Név: {v.Vezeteknev} {v.Keresztnev}");
                Console.WriteLine($"     Születési dátum: {v.Szulido:yyyy.MM.dd}");
                Console.WriteLine($"     E-mail: {v.Email}");
                Console.WriteLine($"     Felnőtt: {(v.Elmult18 ? "Igen" : "Nem")}");

                if (v.Foglalasok.Count > 0)
                {
                    Console.WriteLine("     Foglalások:");
                    var foglalasokDatumSzerint = v.Foglalasok.GroupBy(f => f.Date)
                                                             .OrderBy(g => g.Key);
                    foreach (var datumGroup in foglalasokDatumSzerint)
                    {
                        Console.Write($"       {datumGroup.Key:yyyy.MM.dd}: ");
                        var orak = datumGroup.Select(f => f.Hour).OrderBy(o => o);
                        Console.WriteLine(string.Join(", ", orak.Select(o => $"{o}:00-{o + 1}:00")));
                    }
                }
                else
                {
                    Console.WriteLine("     Foglalások: Nincsenek");
                }
                Console.WriteLine();
            }
        }

        static void FoglalasModositasa(Dictionary<DateTime, List<Versenyzo>> foglalasok, List<Versenyzo> versenyzok)
        {
            Console.Clear();

            // verenytok kivalasztasa
            Console.WriteLine("Versenyzők listája:");
            for (int i = 0; i < versenyzok.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {versenyzok[i].Azon} - {versenyzok[i].Vezeteknev} {versenyzok[i].Keresztnev}");
            }

            Console.Write("\nVálassz egy versenyzőt (sorszám vagy azonosító): ");
            string input = Console.ReadLine();

            Versenyzo kivalasztottversenyzo = null;

            //versenyzo kereses
            if (int.TryParse(input, out int sorszam) && sorszam >= 1 && sorszam <= versenyzok.Count)
            {
                kivalasztottversenyzo = versenyzok[sorszam - 1];
            }
            else
            {
                kivalasztottversenyzo = versenyzok.FirstOrDefault(v =>
                    v.Azon.Equals(input, StringComparison.OrdinalIgnoreCase));
            }

            if (kivalasztottversenyzo == null)
            {
                Console.WriteLine("Nem található ilyen versenyző!");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nKiválasztott versenyző: {kivalasztottversenyzo.Azon}");
            Console.WriteLine($"Név: {kivalasztottversenyzo.Vezeteknev} {kivalasztottversenyzo.Keresztnev}");

            // foglalasok megjelenitese
            if (kivalasztottversenyzo.Foglalasok.Count > 0)
            {
                Console.WriteLine("\nAktuális foglalások:");
                var foglalasokDatumSzerint = kivalasztottversenyzo.Foglalasok
                    .GroupBy(f => f.Date)
                    .OrderBy(g => g.Key);

                foreach (var datumGroup in foglalasokDatumSzerint)
                {
                    Console.WriteLine($"  {datumGroup.Key:yyyy.MM.dd}:");
                    var orak = datumGroup.Select(f => f.Hour).OrderBy(o => o);
                    foreach (var ora in orak)
                    {
                        Console.WriteLine($"    - {ora}:00-{ora + 1}:00");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nNincsenek aktuális foglalások.");
            }

            // regi foglalas torlese
            foreach (var foglalas in kivalasztottversenyzo.Foglalasok.ToList())
            {
                if (foglalasok.ContainsKey(foglalas))
                {
                    foglalasok[foglalas].Remove(kivalasztottversenyzo);
                }
            }
            kivalasztottversenyzo.Foglalasok.Clear();

            // uj foglalas beirasa
            Console.Write("\nAdd meg az új dátumot (éééé.hh.nn): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime ujDatum))
            {
                Console.WriteLine("Hibás dátum formátum!");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            // datum ellenorzes
            if (ujDatum < DateTime.Today)
            {
                Console.WriteLine("Csak jövőbeli dátumra lehet foglalni!");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            Console.Write("Add meg a foglalás időtartamát (1 vagy 2 óra): ");
            if (!int.TryParse(Console.ReadLine(), out int oraszam) || (oraszam != 1 && oraszam != 2))
            {
                Console.WriteLine("Csak 1 vagy 2 óra megadható!");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            Console.Write($"Add meg a kezdő órát (8-{(oraszam == 1 ? 18 : 17)}): ");
            if (!int.TryParse(Console.ReadLine(), out int kezdoora) || kezdoora < 8 || kezdoora > (oraszam == 1 ? 18 : 17))
            {
                Console.WriteLine($"Hibás óra! Csak 8-{(oraszam == 1 ? 18 : 17)} közötti érték megadható.");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            // Kapacitás ellenőrzése
            bool szabadidopont = true;
            List<int> valsazottidopont = new List<int>();

            for (int i = 0; i < oraszam; i++)
            {
                int ora = kezdoora + i;
                valsazottidopont.Add(ora);
                DateTime idopont = new DateTime(ujDatum.Year, ujDatum.Month, ujDatum.Day, ora, 0, 0);

                if (foglalasok.ContainsKey(idopont) && foglalasok[idopont].Count >= 20)
                {
                    Console.WriteLine($"A {ora}:00 időpont már megtelt (20 fő)!");
                    szabadidopont = false;
                }
            }

            if (!szabadidopont)
            {
                Console.WriteLine("Nem sikerült a foglalás módosítása - egyes időpontok megteltek!");
                Console.WriteLine("\nNyomj Entert a visszalépéshez...");
                Console.ReadLine();
                return;
            }

            // Új foglalások rögzítése
            foreach (int ora in valsazottidopont)
            {
                DateTime ujIdopont = new DateTime(ujDatum.Year, ujDatum.Month, ujDatum.Day, ora, 0, 0);

                if (!foglalasok.ContainsKey(ujIdopont))
                {
                    foglalasok[ujIdopont] = new List<Versenyzo>();
                }

                foglalasok[ujIdopont].Add(kivalasztottversenyzo);
                kivalasztottversenyzo.Foglalasok.Add(ujIdopont);
            }

            Console.WriteLine("\n✓ A foglalás sikeresen módosítva!");
            Console.WriteLine($"Új foglalás: {ujDatum:yyyy.MM.dd} {string.Join(", ", valsazottidopont.Select(o => $"{o}:00-{o + 1}:00"))}");
            Console.WriteLine("\nNyomj Entert a visszalépéshez...");
            Console.ReadLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string nev = "Frangikart";
            string cim = "6000 Kecskemét Zsinór utca 420";
            string[] vezeteknevek = File.ReadAllText("vezeteknevek.txt", Encoding.UTF8).Split(',');
            string[] keresztnevek = File.ReadAllText("keresztnevek.txt", Encoding.UTF8).Split(',');

            List<Versenyzo> versenyzok = new List<Versenyzo>();
            Random rnd = new Random();

            // versenyzok legeneralasa
            int versenyzoSzam = rnd.Next(100, 151);
            for (int i = 0; i < versenyzoSzam; i++)
            {
                string vnev = vezeteknevek[rnd.Next(vezeteknevek.Length)].Replace("'", "").Trim();
                string knev = keresztnevek[rnd.Next(keresztnevek.Length)].Replace("'", "").Trim();
                versenyzok.Add(new Versenyzo(vnev, knev));
            }

            // foglalasok ellenorzes
            Dictionary<DateTime, List<Versenyzo>> foglalasok = new Dictionary<DateTime, List<Versenyzo>>();
            DateTime ma = DateTime.Today;
            DateTime honapVege = new DateTime(ma.Year, ma.Month, DateTime.DaysInMonth(ma.Year, ma.Month));

            // idopontok letrehozasa
            for (DateTime nap = ma; nap <= honapVege; nap = nap.AddDays(1))
            {
                for (int ora = 8; ora < 19; ora++)
                {
                    foglalasok[new DateTime(nap.Year, nap.Month, nap.Day, ora, 0, 0)] = new List<Versenyzo>();
                }
            }

            // foglalasok generalasa
            foreach (var versenyzo in versenyzok)
            {
                int oraszam = rnd.Next(1, 3); 
                DateTime randomNap = ma.AddDays(rnd.Next((honapVege - ma).Days + 1));
                int kezdoOra = rnd.Next(8, oraszam == 1 ? 19 : 18); 

                bool szabad = true;
                for (int i = 0; i < oraszam; i++)
                {
                    DateTime idopont = new DateTime(randomNap.Year, randomNap.Month, randomNap.Day, kezdoOra + i, 0, 0);
                    if (foglalasok[idopont].Count >= 20)
                    {
                        szabad = false;
                        break;
                    }
                }

                // foglalas rogzitese
                if (szabad)
                {
                    for (int i = 0; i < oraszam; i++)
                    {
                        DateTime idopont = new DateTime(randomNap.Year, randomNap.Month, randomNap.Day, kezdoOra + i, 0, 0);
                        foglalasok[idopont].Add(versenyzo);
                        versenyzo.Foglalasok.Add(idopont);
                    }
                }
            }

            
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Pálya: {nev}");
                Console.WriteLine($"Cím: {cim}");
                Console.WriteLine($"Nyitvatartás: 8:00 - 19:00\n");

                idopontmegjelenites(foglalasok);

                Console.WriteLine("1 - Foglalás módosítása");
                Console.WriteLine("2 - Versenyzők listázása");
                Console.WriteLine("3 - Kilépés");
                Console.Write("\nVálassz egy opciót: ");

                string valasz = Console.ReadLine();

                if (valasz == "3")
                {
                    Console.WriteLine("Kilépés...");
                    break;
                }
                else if (valasz == "1")
                {
                    FoglalasModositasa(foglalasok, versenyzok);
                }
                else if (valasz == "2")
                {
                    Console.Clear();
                    versenyzokkiirasa(versenyzok);
                    Console.WriteLine("Nyomj Entert a visszalépéshez...");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Érvénytelen opció! Nyomj Entert...");
                    Console.ReadLine();
                }
            }
        }
    }
}