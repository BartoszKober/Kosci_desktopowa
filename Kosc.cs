using System;

namespace GraWkosci8
{
    public class Kosc
    {
        public static int LiczbaInstancji = 0;

        public string[] NazwyObrazow = { "kosc0.png", "kosc1.png", "kosc2.png", "kosc3.png", "kosc4.png", "kosc5.png", "kosc6.png" };

        public int LiczbaOczek;
        public int IdentyfikatorPliku;
        public bool CzyDostepna;

        private static Random rnd = new Random();

        public Kosc(int w)
        {
            if (w >= 1 && w <= 6)
            {
                LiczbaOczek = w;
                IdentyfikatorPliku = w;
            }
            else
            {
                LiczbaOczek = 0;
                IdentyfikatorPliku = 0;
            }

            CzyDostepna = true;
            LiczbaInstancji++;
        }

        public Kosc()
        {
            int los = rnd.Next(1, 7);
            LiczbaOczek = los;
            IdentyfikatorPliku = los;

            CzyDostepna = true;
            LiczbaInstancji++;
        }

        public void Rzuc()
        {
            if (CzyDostepna)
            {
                int los = rnd.Next(1, 7);
                LiczbaOczek = los;
                IdentyfikatorPliku = los;
            }
        }
    }
}