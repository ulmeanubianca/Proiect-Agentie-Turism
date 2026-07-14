using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace proiect
{
    [Serializable]
    [XmlInclude(typeof(Turist))]
    public abstract class Persoana
    {
        private string nume;
        private string prenume;
        private string cnp;
        private string email;

        protected Persoana()
        {
        }

        protected Persoana(string nume, string prenume, string cnp, string email)
        {
            this.nume = nume;
            this.prenume = prenume;
            this.cnp = cnp;
            this.email = email;
        }

        public string Nume { get => nume; set => nume = value; }
        public string Prenume { get => prenume; set => prenume = value; }
        public string Cnp { 
            get => cnp;
            set {
                if(value.Length ==13) cnp=value;
                else throw new ArgumentException("CNP invalid");
            } 
        }
        public string Email { get => email; set => email = value; }

    }
}
