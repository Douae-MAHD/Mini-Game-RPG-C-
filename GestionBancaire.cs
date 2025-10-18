using GestionBancaire;

namespace GestionBancaire
{
    class CompteBancaire
    {

        public int NumeroCompte;
        public string NomProprietaire;
        public double Solde;

        public CompteBancaire(int numeroCompte, string nomProprietaire, double solde)
        {
            NumeroCompte = numeroCompte;
            NomProprietaire = nomProprietaire;
            Solde = solde;
        }

        public double Deposer(double montant)
        {
            return Solde += montant;
        }
        public void Retirer(double montant)
        {
            if (Solde > montant)
            {
                Solde -= montant;
            }
            else
            {
                Console.WriteLine("votre solde inssufesant");
            }
        }
        public double ObtenirSolde()
        {
            return Solde;
        }
        public void Transfert(CompteBancaire c, double montant)
        {
            double M = c.Solde;
            M -= montant;
            Solde += M;
        } 
            
        }

    }
    //class Program
    //{
        // Méthode principale : point d'entrée du programme
        //static void Main(string[] args)
        //{
            //CompteBancaire Compte1 = new CompteBancaire( 3445,"Douae",10000);
            //Console.WriteLine(Compte1.NomProprietaire);
        //}
    //}

