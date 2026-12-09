using System;
using System.Collections.Generic;
using System.Text;

namespace csharp_opdracht18
{
    internal class Klant
    {
        private int id;
        private string naam;
        public static List<Klant> klanten;
        private int telefoonnummer;

        public Klant(int id, string naam, int telefoonnummer)
        {
            this.id = id;
            this.naam = naam;
            this.telefoonnummer = telefoonnummer;
        }
        public static List<Klant> Initialiseer()
        {
            List<Klant> klanten = new List<Klant>();
            klanten.Add(new Klant(1, "Marijke", 0612345678));
            klanten.Add(new Klant(2, "Jan", 0612345677));
            klanten.Add(new Klant(3, "Tim", 0612345666));
            klanten.Add(new Klant(3, "Matt", 0612345555));
            klanten.Add(new Klant(3, "Jeff", 0612344444));
            return klanten;
        }

        public string printklant()
        {
            return $"{id} {naam} {telefoonnummer}";
        }




    }


}
