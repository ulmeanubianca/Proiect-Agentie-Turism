using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace proiect
{
    public enum TipServiciu { Hotel, Pensiune, Vila, Apartament, Cabana, Resort }
    [Serializable]
    [XmlRoot("Serviciu")] //îi spune serializer-ului să trateze clasa ca pe un obiect complex, nu ca pe o simplă listă --> din cauza iEnumerable!
    public class Serviciu:ICalculCost,IComparable,ICloneable,IEnumerable
    {
        private string destinatie;
        private TipServiciu tip;
        private decimal pretNoapte;
        private int nrNopti;
        private int rating; //1-10
        private int capacitate; //cate locuri mai sunt disponibile
        private string[] facilitati; //serviciu[0] îți va returna "Wi-Fi", serviciu[1] îți va returna "Mic dejun inclus"

        public Serviciu()
        {
            destinatie = "Necunoscuta";
            facilitati = new string[0];
        }

        public Serviciu(string destinatie, TipServiciu tip, decimal pretNoapte, int nrNopti, int rating, int capacitate, string[] facilitati)
        {
            this.destinatie = destinatie;
            this.tip = tip;
            this.pretNoapte = pretNoapte;
            this.nrNopti=nrNopti;
            this.rating = rating;
            this.capacitate = capacitate;
            this.facilitati = facilitati; //shallow copy!!
        }

        public string Destinatie { get => destinatie; set => destinatie = value; }
        public TipServiciu Tip { get =>tip; set=>tip=value; }
        public decimal PretNoapte { get => pretNoapte; set { if (value >= 0) pretNoapte = value; } }
        public int Rating
        {
            get => rating;
            set { if (value >= 1 && value <= 10) rating = value; }
        }
        public int Capacitate { get => capacitate; set { if (value >= 0) capacitate = value; } }

        public int NrNopti { get => nrNopti; set { if (value >= 0) nrNopti = value; } }
        // DECORĂM vectorul de facilități ca să fie salvat curat în XML ca o listă de string-uri elementară
        [XmlArray("Facilitati")]
        [XmlArrayItem("Facilitate")]
        public string[] Facilitati { get => facilitati; set => facilitati=value; }

        [XmlIgnore]
        public string this[int index]
        {
            get => facilitati[index];
            set => facilitati[index] = value;
        }
        public decimal CalculeazaCost()
        {
            return this.pretNoapte*this.nrNopti;
        }
        public object Clone()
        {
            Serviciu s = new Serviciu(destinatie, tip, pretNoapte, nrNopti, rating, capacitate, facilitati);
            return s;
        }
        public int CompareTo(object obj)
        {
            if(obj is Serviciu)
            {
                Serviciu s=(Serviciu)obj;
                return rating.CompareTo(s.rating);
            }
            throw new Exception("obiectul nu poate fi comparat, nu e un serviciu"); //in caz ca obiectul primit nu e Serviciu
        }

        public static explicit operator decimal(Serviciu s) //conversia la decimal returneaza pretul
        {
            return s.pretNoapte;
        }
        public static Serviciu operator +(Serviciu s, string facilitateNoua)//s+="Wi-Fi"
        {
            if (s.facilitati == null)
            {
                s.facilitati = new string[] { facilitateNoua };
            }
            else
            {
                string[] temp = new string[s.facilitati.Length + 1];
                for (int i = 0; i < s.facilitati.Length; i++)
                {
                    temp[i] = s.facilitati[i];
                }

                temp[temp.Length - 1] = facilitateNoua;
                s.facilitati = temp;
            }

            return s;
        }
        public IEnumerator GetEnumerator() //pentru pracurgerea cu foreach 
        {
            return facilitati.GetEnumerator();
        }
        //Metoda ceruta exclusiv de XmlSerializer pentru clasele care implementează IEnumerable
        public void Add(object obj)
        { 
        }
    }

    [Serializable]
    public class ServiciuXML
    {
        public string Destinatie { get; set; }
        public TipServiciu Tip { get; set; }
        public decimal PretNoapte { get; set; }
        public int Rating { get; set; }
        public int Capacitate { get; set; }
        public int NrNopti { get; set; }
        public string[] Facilitati { get; set; }
    }
}
