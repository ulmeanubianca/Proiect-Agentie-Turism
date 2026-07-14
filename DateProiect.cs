using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace proiect
{
    [Serializable]
    public class DateProiect
    {
        public List<Turist> Clienti { get; set; }
        public List<Tranzactie> Rezervari { get; set; }
        public List<Serviciu> Servicii { get; set; }
        public List<ServiciuXML> ServiciiXML { get; set; }
        public List<TranzactieXML> RezervariXML { get; set; }
        public DateProiect()
        {
            Clienti = new List<Turist>();
            Rezervari = new List<Tranzactie>();
            Servicii = new List<Serviciu>();
            ServiciiXML = new List<ServiciuXML>();
            RezervariXML = new List<TranzactieXML>();
        }
    }
}
