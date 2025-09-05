using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libPizza
{
    internal class Gestion
    {

        private List<Client> mesClients;
        private List<Commande> mesCommandes;
        private List<Pizza> mesPizzas;

        public Gestion(List<Client> mesClients, List<Commande> mesCommandes, List<Pizza> mesPizzas)
        {
            this.mesClients = mesClients;
            this.mesCommandes = mesCommandes;
            this.mesPizzas = mesPizzas;
        }

        public List<Client> MesClients
        {
            get { return mesClients; }
            set { mesClients = value; }
        }

        public List<Commande> MesCommandes
        {
            get { return mesCommandes; }
            set { mesCommandes = value;}
        }

        public List<Pizza> MesPizzas
        {
            get { return mesPizzas; }
            set { mesPizzas = value;}
        }


    }
}
