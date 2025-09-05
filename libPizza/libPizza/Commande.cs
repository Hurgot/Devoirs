using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libPizza
{
    public class Commande
    {
        private Client monClient;
        private List<Pizza> mesPizzas;
        private static int numCommande;
        private string aEmporter;

        public Commande(string aEmporter, Client monClient, List<Pizza> mesPizzas)
        {
            numCommande++;
            this.aEmporter = aEmporter;
            this.monClient = monClient;
            this.mesPizzas = mesPizzas;
        }

        public Client MonClient
        {
            get { return monClient; }
            set { monClient = value; }
        }

        public List<Pizza> MesPizzas
        {
            get { return mesPizzas; }
            set { mesPizzas = value; }
        }

        public string AEmporter
        {
            get { return aEmporter; }
            set { aEmporter = value; }
        }

        public void Afficher()
        {
            Console.WriteLine($"Commande numéro : {numCommande}");
        }

        public void AjouterNouvellePizza(Pizza p)
        {
            MesPizzas.Add(p);
        }
            
        public int GetQuantiteTotalePizzas()
        {
            return numCommande;
        }


    }
}
