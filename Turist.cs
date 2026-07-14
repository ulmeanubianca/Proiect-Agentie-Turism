using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect
{
    [Serializable]
    public class Turist:Persoana,ICloneable
    {
        private decimal bugetDisponibil; //pt a compara daca un turist isi permite un anumit serviciu
        private bool esteFidel; //daca e client vechi,poate primi reducere (calcul in tranzactie)

        public Turist()
        {
        }

        public Turist(decimal bugetDisponibil, bool esteFidel, string nume, string prenume, string cnp, string email) : base(nume, prenume,cnp,email)
        {
            this.bugetDisponibil = bugetDisponibil;
            this.esteFidel = esteFidel;
        }

        public decimal BugetDisponibil { 
            get=>bugetDisponibil;
            set {
                if (value >=0) bugetDisponibil = value;
            } 
        }
        public bool EsteFidel { get => esteFidel; set => esteFidel = value; }

        //in aplicatie, clientul isi poate introduce un buget virtual pentru a-si organiza mai multe calatorii in functie de acesta
        public static Turist operator -(Turist t, decimal suma) //i se scade dupa ce face o tranzactie
        {
            t.BugetDisponibil -= suma;
            return t;
        }
        public static Turist operator +(Turist t, decimal depozit)
        {
            t.BugetDisponibil += depozit;
            return t;
        }
        public override string ToString()
        {
            return $"{Nume} {Prenume} {Cnp} {BugetDisponibil} {esteFidel}";
        }

        public object Clone()
        {
            return new Turist(bugetDisponibil, esteFidel, Nume, Prenume, Cnp, Email);
        }
    }
}
