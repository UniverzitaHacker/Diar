using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diar
{
    internal class Diar
    {
        private Databaze databaze = new Databaze();

        public DateTime ZjistiDatum()
        {
            Console.WriteLine("Uveďte datum !");
            DateTime datumCas;
            while (!DateTime.TryParse(Console.ReadLine(), out datumCas))
            {
                Console.WriteLine("Neplatný formát zadejteznovu");
            }
            return datumCas;



        }

       // public void PridejZaznam() -Píčovina ze zadání 
       public void Create()
        {
            DateTime datumCas = ZjistiDatum();
            Console.WriteLine("Vložte text zaznamu");
            string text = Console.ReadLine();
            databaze.PridejZaznam(datumCas,text);
        }

        public void Read()
        {
            DateTime datum = ZjistiDatum();

            List<Zaznam> zaznamy = databaze.NajdiZaznam(datum);

            foreach (Zaznam z in zaznamy)

                Console.WriteLine(z);
            

        }



    }


}
