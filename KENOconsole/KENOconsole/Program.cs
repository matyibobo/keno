namespace KENOconsole
{
    internal class Program
    {
        static List<NapiKeno> huzasok = new List<NapiKeno>();
        static void Main(string[] args)
        {
            Beolvas("huzasok.csv");
            Hibak();
            Nyeremeny();
            BaratNyer();
        }

        public static void Beolvas(string fajl)
        {
            foreach (string sor in File.ReadAllLines(fajl).Skip(1))
            {
                huzasok.Add(new NapiKeno(sor));
            }
            Console.WriteLine("6. feladat: Állomány beolvasása sikeres!");
        }
        public static void Hibak()
        {
            int hibakSzama = 0;
            foreach (NapiKeno huzas in huzasok)
            {
                if (huzas.Helyes() == false) hibakSzama++;
            }
            Console.WriteLine($"7. feladat: Hibás sorok száma: {hibakSzama}");
        }

        static int Szorzo(NapiKeno keno, List<int> tippek)
        {
            Dictionary<String, int> nyeroParok = new Dictionary<string, int>(){
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };
            int jatekTipus = tippek.Count;
            int talalatokSzama = keno.TalalatSzam(tippek);
            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.Keys.Contains(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }

        static void Nyeremeny()
        {
            NapiKeno utolso = huzasok.OrderBy(h => h.ev).ThenBy(h => h.het).ThenBy(h => h.nap).Last();

            Console.WriteLine("9. feladat: Nyeremény számítása");
            Console.WriteLine("Kérem a tippjét! Vesszőve elválasztva sorolja fel a számokat:");

            List<int> tippek;
            while (true)
            {
                tippek = Console.ReadLine().Split(',').Select(int.Parse).ToList();
                if (tippek.Count < 1 || tippek.Count > 10)
                {
                    Console.WriteLine("A játéktípus 1..10 lehet!");
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine("Kérem a fogadási összeget!");

            int tet = 0;
            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out int szam))
                {
                    Console.WriteLine("Hibás összeg!");
                }
                else if (tet < 200 || tet > 1000 || tet % 200 != 0)
                {
                    Console.WriteLine("Hibás összeg!");
                }
                else
                {
                    tet = szam;
                    break;
                }
            }

            int szorzo = Szorzo(utolso, tippek);
            int nyeremeny = szorzo * tet;

            if (nyeremeny != 0) Console.WriteLine($"Nyereménye: {nyeremeny}");
            else Console.WriteLine("Sajnos nem nyert!");
        }
        static void BaratNyer()
        {
            Console.WriteLine("10. feladat:");
            List<int> baratom_szamai = new List<int>() { 17, 28, 32, 44, 54, 63, 72, 75 };
            int baratom_osszege = 200 * 4;
            Console.WriteLine($"{baratom_szamai.Count}-as játék 2020-ban, tét:4X [{baratom_szamai.ToString()}]");
            int osszes_nyert = 0;
            huzasok.Where(x => x.ev == 2020).ToList().ForEach(x => {
                int nyert = baratom_osszege * Szorzo(x, baratom_szamai);
                if (nyert == 0) return;
                osszes_nyert += nyert;
                Console.WriteLine($"{x.huzasDatum} - {nyert}");
            });
            Console.WriteLine($"Összesen {huzasok.Where(x => x.ev == 2020).Count() * baratom_osszege} Ft-ot költött Kenóra");
            Console.WriteLine($"Összesen {osszes_nyert} Ft-ot nyert");
        }
    }
}
