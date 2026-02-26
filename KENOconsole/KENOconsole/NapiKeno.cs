using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KENOconsole
{
    class NapiKeno
    {
        public int ev;
        public int het;
        public int nap;
        public string huzasDatum;
        public List<int> huzottSzamok;

        public NapiKeno(string sor)
        {
            string[] adatok = sor.Split(';');
            huzottSzamok = new();

            ev = Convert.ToInt32(adatok[0]);

            if (Convert.ToInt32(adatok[1]) < 1)
            {
                het = 1;
            }
            else if (Convert.ToInt32(adatok[1]) > 52)
            {
                het = 52;
            }
            else
            {
                het = Convert.ToInt32(adatok[1]);
            }

            if (Convert.ToInt32(adatok[2]) < 1)
            {
                nap = 1;
            }
            else if (Convert.ToInt32(adatok[2]) > 7)
            {
                nap = 7;
            }
            else
            {
                nap = Convert.ToInt32(adatok[2]);
            }

            huzasDatum = adatok[3];

            for (int i = 4; i < adatok.Length; i++)
            {
                if (adatok[i] != null) huzottSzamok.Add(Convert.ToInt32(adatok[i]));
            }

            int szam = 1;
        }
        public int TalalatSzam(List<int> tippek)
        {
            int osszeg = 0;

            foreach (int tipp in tippek)
            {
                foreach (int huzott in huzottSzamok)
                {
                    if (tipp == huzott) osszeg++;
                }
            }
            return osszeg;
        }

        public bool Helyes()
        {
            return huzottSzamok.Count() == 20 && huzottSzamok.Distinct().Count() == 20;
        }
    }
}
