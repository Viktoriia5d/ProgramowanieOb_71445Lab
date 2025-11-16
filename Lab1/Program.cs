using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Program 
    {
        static void Main()
        {
            string x = "To jest cwiczenie 1";
            Console.WriteLine(x);
        }
    }

    class Zwierze
    {
        private string nazwa;
        private string gatunek;
        private int liczba_nog;
        private static int liczbaZwierzat = 0;

        public Zwierze()
        {
            this.nazwa = "Rex";
            this.gatunek = "Pies";
            this.liczba_nog = 4;

            liczbaZwierzat++;
        }

        public Zwierze(string newNazwa, string newGatunek, int newLiczba_nog)
        {
            this.nazwa = newNazwa;
            this.gatunek = newGatunek;
            this.liczba_nog = newLiczba_nog;

            liczbaZwierzat++;
        }

        public Zwierze(Zwierze inneZwierze)
        {
            this.nazwa = inneZwierze.nazwa;
            this.gatunek = inneZwierze.gatunek;
            this.liczba_nog = inneZwierze.liczba_nog;

            liczbaZwierzat++;

        }

        public void daj_glos()
        {
            if (this.gatunek == "Pies")
            {
                Console.WriteLine("Hau! Hau!");
            }
            else if (this.gatunek == "Kot")
            {
                Console.WriteLine("Miau!");
            }
            else if (this.gatunek == "Krowa")
            {
                Console.WriteLine("Muuu!");
            }
            else
            {
                Console.WriteLine("To zwierzę nie wydaje żadnego znanego mi głosu.");
            }
        }

        public static int aktualnaliczbaZw() 
        {
            return liczbaZwierzat;

        }
    }
}
