using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diar
{
     class Zaznam
    {
        public DateTime DatumCas { get; set; }
        public string Text { get; set; }
        //  CHYBA  - vlastnosti s malým písmenem 

        public Zaznam(DateTime datumCas, string text)
        {
            DatumCas = datumCas;
            Text = text;
        }

        public override string ToString()
        {
            return DatumCas + Text; 
        }
    }
}
