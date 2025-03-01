using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diar
{
    internal class Databaze
    {
        private List<Zaznam> zaznamy = new List<Zaznam>();

        //public Databaze()
        //{
        //    zaznamy = new List<Zaznam>(); - Lze bez konstruktoru
        //}

        public void PridejZaznam(DateTime datumCas, string text)
        {
            zaznamy.Add(new Zaznam(datumCas, text));

        }

        // public void NajdiZaznam(DateTime datum) CHYBA - metoda vrací objekt "nalezene" v listu
        public List<Zaznam> NajdiZaznam(DateTime datum)
        {
            // CHYBA nedklaroval jsem novou proměnou listu 
            List<Zaznam> nalezene = new List<Zaznam>();
            foreach(Zaznam z in zaznamy)
            {
                if (z.DatumCas == datum) ;

                nalezene.Add(z);
                
            }
            return nalezene;
        }

       // public List<Zaznam> VymazZaznam(DateTime datum) CHYBA metoda nic nevrací 
       public void VymazZaznam(DateTime datum)
        {
            List<Zaznam> smazat = NajdiZaznam(datum);
            foreach(Zaznam z in smazat)
            {
                zaznamy.Remove(z);
            }
        }
    }
}
