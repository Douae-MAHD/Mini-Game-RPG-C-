using System;
using System.Collections.Generic;
using CreaturesNamespace;
using PersonnagesNamespace;
class Program
{
    static void Main()
    {  

        List<Creatures> creatures = new List<Creatures>()
        {
            new AraigneeVenimeuse() , new Ogre() , new Dragonnet() , new Zombie() , new LoupGeant()
        };

       
        Personnages player = new Personnages("",1,1,1,1);

        Console.WriteLine("Bienvenue dans Mini-RPG!");
        Console.WriteLine(" Choisissez votre personnage: \n  1. Guerrier \n 2. Archer \n 3. Magicie" );
        string nbr = Console.ReadLine();
        switch (nbr) {
            case "1" :
               player = new Guerrier() ;
               break;
            case "2" :
                player = new Archer();
                break;
            case "3" :
                player = new Magicien(); 
                break;
            default :
                Console.WriteLine("le choix invalide, vous prenez un Guerrier par défaut.");
                player = new Magicien();
                break;
        }
        Console.WriteLine("Vous avez choisi le " + player.Nom);
        
        while(player.pointsVie>0 && creatures.Count>0){

            Random random = new Random();
            int index = random.Next(creatures.Count);
            Creatures randomCreature = creatures[index];
            Console.WriteLine("Un " + randomCreature.Nom + " apparaît!");
            

            while (randomCreature.pointsVie>0)
            {
                if (player.pointsVie>0){
                    player.Attaquer(randomCreature);
                    randomCreature.Attaquer(player);
                }
                else 
                    break;

                
            }
            creatures.Remove(randomCreature);
            player.pointsVie += 10;
            Console.WriteLine(player.pointsVie);
        }
        Console.WriteLine(" Vous etes Mort ");
        
        

    }
}
