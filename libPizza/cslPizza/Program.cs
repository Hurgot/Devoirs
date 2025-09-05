using libPizza;
class Program
{
    private static void Main(string[] args)
    {
        Pizza pizza1 = new Pizza("Reine");
        Pizza pizza2 = new Pizza("Calzone");
        List<Pizza> lstpizza = new List<Pizza>();
        lstpizza.Add(pizza1);
        lstpizza.Add(pizza2);

        Console.WriteLine(pizza1.GetNomPizza());
        Console.WriteLine(pizza2.GetNomPizza());

        Client client1 = new Client("21 rue Charles de Gaulle", "77280", "Boudet", "Hugo", "0785030624", "Othis");
        

        Commande commande1 = new Commande("oui", client1, lstpizza);
     

        commande1.Afficher();




    }
}