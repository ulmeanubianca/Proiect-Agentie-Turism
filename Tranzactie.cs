using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect
{
    [Serializable]
    public class Tranzactie: ICalculCost,IComparable,ICloneable
    {
        //leaga un turist de un serviciu
        private int idRezervare;
        private Turist client;
        private Serviciu pachetAles;
        private DateTime dataPlecarii;
        private int nrPersoane;
        private float discount; //daca au

         public Tranzactie(int idRezervare, Turist client, Serviciu pachetAles, DateTime dataPlecarii, int nrPersoane, float discount)
        {
            this.idRezervare = idRezervare;
            this.client = client;
            this.pachetAles = pachetAles;
            this.dataPlecarii = dataPlecarii;
            this.nrPersoane = nrPersoane;
            this.discount = discount;
        }
        public Tranzactie()
        {
        }
        public int IdRezervare { get => idRezervare; set => idRezervare = value; }
        public Turist Client { get => client; set => client = value; }
        public Serviciu PachetAles { get => pachetAles; set => pachetAles = value; }
        public DateTime DataPlecarii { get => dataPlecarii; set => dataPlecarii = value; }
        public int NrPersoane
        {
            get => nrPersoane;
            set { if (value > 0) nrPersoane = value; }
        }
        public float Discount
        {
            get => discount;
            set { if (value >= 0 && value <= 100) discount = value; }
        }
        public decimal CalculeazaCost()
        {
            decimal costTotal = pachetAles.CalculeazaCost() * nrPersoane;
            if (client.EsteFidel && discount!=0)
            {
                costTotal = costTotal * (1-(decimal)(discount/100)); // nu pot inmulti decimal cu float, discountul e introdus cu valori 0-100
            }

            return costTotal;
        }

        public object Clone()
        {
            Tranzactie t = new Tranzactie(idRezervare,(Turist)client.Clone(),(Serviciu)pachetAles.Clone(),dataPlecarii,nrPersoane,discount);
            return t;
        }

        public int CompareTo(object obj) //compar in functie de costul total
        {
            if(obj is Tranzactie)
            {
                Tranzactie t= (Tranzactie)obj;
                return this.CalculeazaCost().CompareTo(t.CalculeazaCost());
            }
            throw new Exception("obiectul nu poate fi comparat, nu e o tranzactie"); //in caz ca obiectul primit nu e Serviciu
        }

        public void validareBuget()
        {
            if (client.BugetDisponibil < this.CalculeazaCost())
            {
                throw new Exception("Buget disponibil insuficient!");
            }
        }
        public override string ToString()
        {
            return $"{Client.Nume};{PachetAles.Destinatie};{NrPersoane}";
        }

        public void verificaDisponibilitate()
        {
            if (nrPersoane > pachetAles.Capacitate)
            {
                throw new Exception("Pachetul ales este indisponibil pentru numarul de persoane dorit!");
            }
        }
    }
    [Serializable]
    public class TranzactieXML
    {
        public int IdRezervare { get; set; }
        public string CnpClient { get; set; }
        public string DestinatieServiciu { get; set; }
        public DateTime DataPlecarii { get; set; }
        public int NrPersoane { get; set; }
        public float Discount { get; set; }
    }
}
