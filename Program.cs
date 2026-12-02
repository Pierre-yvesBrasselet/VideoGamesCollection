namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles = { "Planet Coaster", "League of legend", "Hollow knight", "Ace attorney", "DJ Max respect V" };
        string[] minutesPlayed = { "17 082", "68 643", "1 836", "1 260", "4 698" };
        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine(gameTitles[i] + " - " + minutesPlayed[i] + " minutes");
        }
    }
}