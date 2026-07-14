using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect
{
    [Serializable]
    public class Agentie : IEnumerable<Tranzactie>
    {
        private string nume;
        private BindingList<Serviciu> pacheteDisponibile = new BindingList<Serviciu>();
        private BindingList<Tranzactie> rezervariEfectuate = new BindingList<Tranzactie>();
        private BindingList<Turist> bazaDateClienti = new BindingList<Turist>();
        public Agentie(string nume) { this.nume = nume; }
        public Agentie() { }

        public BindingList<Turist> BazaDateClienti { get => bazaDateClienti; set =>bazaDateClienti=value; } 
        public BindingList<Serviciu> PacheteDisponibile { get => pacheteDisponibile; set => pacheteDisponibile=value; }
        public BindingList<Tranzactie> RezervariEfectuate { get => rezervariEfectuate; set => rezervariEfectuate = value; }

        public void RealizeazaVanzare(Tranzactie t)
        {
            decimal pretFinal = t.CalculeazaCost();
            if (t.PachetAles.Capacitate <= 0)
            {
                throw new Exception("Nu mai sunt locuri!");
            }            
            if (t.Client.BugetDisponibil < pretFinal)
            {
                throw new Exception("Buget insuficient!");
            }
            if (t.PachetAles.Capacitate < t.NrPersoane)
            {
                throw new Exception("Nu sunt suficiente locuri disponibile pentru grupul selectat!");
            }
            rezervariEfectuate.Add(t);
            t.PachetAles.Capacitate -= t.NrPersoane; //scaden locurile din oferta
            t.Client.BugetDisponibil -= pretFinal; //scadem pretul din bugetul total al clientului

        }
        public List<Tranzactie> GetIstoricTurist(string cnp)
        {
            List<Tranzactie> istoric = new List<Tranzactie>();
            foreach (var rezervare in this)
            {
                if (rezervare.Client.Cnp == cnp)
                {
                    istoric.Add(rezervare);
                }
            }
            return istoric;
        }
        public IEnumerator<Tranzactie> GetEnumerator() => rezervariEfectuate.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
}
