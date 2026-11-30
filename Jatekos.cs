using System;
using System.Collections.Generic;
using System.Text;

namespace EsportApp
{
    internal class Jatekos
    {
        public string Azonosito { get; set; }
        public string JatekosNev { get; set; }
        public string Csapat { get; set; }
        public string Jatek { get; set; }
        public int Pontszam { get; set; }
        public int Gyozelmek { get; set; }
        public bool Aktiv { get; set; }

        public Jatekos (string azonosito, string jatekisNev, string csapat, string jatek, int pontszam, int gyozelmek, bool aktiv)
        {
            Azonosito = azonosito;
            JatekosNev = jatekisNev;
            Csapat = csapat;
            Jatek = jatek;
            Pontszam = pontszam;
            Gyozelmek = gyozelmek;
            Aktiv = aktiv;
        }

        public override string ToString()
        {
            return $"{Azonosito} {JatekosNev} ({Csapat} - {Jatek}) | Pont: {Pontszam} | Győzelmek: {Gyozelmek}";
        }
    }
}
