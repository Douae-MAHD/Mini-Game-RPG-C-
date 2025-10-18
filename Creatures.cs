namespace CreaturesNamespace

{
using PersonnagesNamespace;
public class Creatures
{
    public string Nom ;
    public int pointsVie;
    public int agilite;
    public int resistance;
    public int force;

    public Creatures(string Nom,int vie, int agilite, int resistance, int force)
    {
        this.Nom = Nom;
        this.pointsVie = vie;
        this.agilite = agilite;
        this.resistance = resistance;
        this.force = force;
    }
    public void Attaquer(Personnages cible) {

        double degats = this.force * 0.5 + this.agilite * 0.2 - cible.resistance * 0.3 ;
        cible.pointsVie -= (int)degats;
        Console.WriteLine($"{Nom} attaque {cible.Nom} et inflige {(int)degats} points de dégâts !");

    }
 
}
    public class LoupGeant : Creatures
    {
        public LoupGeant() : base("LoupGeant",60, 80, 30, 50)
        {
            
        }
    }
    public class Zombie : Creatures
    {
        public Zombie() : base("Zombie",100, 30, 80, 40)
        {
            
        }
    }
    public class Dragonnet : Creatures
    {
        public Dragonnet() : base("Dragonnet",90, 60, 60, 70)
        {
    
        }
    }
    public class Ogre : Creatures
    {
        public Ogre() : base("Ogre",150, 20, 90,100)
        {
            
        }
    }
    public class AraigneeVenimeuse : Creatures
    {
        public AraigneeVenimeuse() : base("AraigneeVenimeuse",50, 90, 20, 40)
        {
           
        }
    }
}
