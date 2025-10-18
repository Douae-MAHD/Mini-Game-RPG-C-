using System;
using CreaturesNamespace;
namespace PersonnagesNamespace
{
public class Personnages
{
    public string Nom ;
    public int pointsVie;
    public int agilite;
    public int resistance;
    public int force;

    public Personnages(string Nom, int pointsVie, int agilite, int resistance, int force)
    {
        this.Nom = Nom;
        this.pointsVie = pointsVie;
        this.agilite = agilite;
        this.resistance = resistance;
        this.force = force;
       
    }

    public void Attaquer(Creatures cible) {

        double degats = this.force * 0.5 + this.agilite * 0.2 - cible.resistance * 0.3 ;
        cible.pointsVie -= (int)degats;
        Console.WriteLine($"{Nom} attaque {cible.Nom} et inflige {(int)degats} points de dégâts !");

    }
 
}
    public class Magicien : Personnages
    {
        public int Magie ;
        public Magicien() : base("Magicien ",70, 50, 40, 100)
        {
           
        }

        private int pointsMagiques;
            public void SeSoigner() {
                if (pointsMagiques >= 10) {
                pointsVie += 30;
                pointsMagiques -= 20;
                Console.WriteLine("Le magicien se soigne!"); 
                }     
        }
    }
    
    public class Guerrier : Personnages
    {
        public Guerrier() : base("Guerrier",120, 40, 80, 90)
        {

        }
    }

    public class Archer : Personnages
    {
        public Archer() : base("Archer",90, 80, 50, 70)
        {
            
        }
    }
}