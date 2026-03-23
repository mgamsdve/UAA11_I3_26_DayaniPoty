namespace UAA11_I3_26_DayaniPoty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tValeurs; // tableau dans lequel on cherche la valeur
            int valeur; // valeur a rechercher dans le tableau
            bool trouve; // vrai si la valeur se trouve dans le tableau, faux sinon
            int nbOccurrences; // nombre d'occurrences de la valeur
            int[] placesOccurences; // tableau des indices des places ou la valeur se trouve
            int nbrValeur; // nombre de valeurs a generer dans le tableau
            string contenuTabValeurs; // version texte du tableau des valeurs
            string contenuPlacesOccurences; // version texte du tableau des indices trouves
            string recommencer; // choix utilisateur pour recommencer avec un autre tableau
            string recommencerMeme; // choix utilisateur pour recommencer dans le meme tableau

            Console.WriteLine("Bienvenue dans le programme de recherche dans un tableau !");

            do
            {
                MethodesProgram.LireEntier("Combien de valeur désirez-vous dans votre tableau ?", out nbrValeur);
                MethodesProgram.tableauRandom(nbrValeur, out tValeurs);
                MethodesProgram.concateneTableau(tValeurs, out contenuTabValeurs);

                Console.WriteLine("Voici le tableau obtenu : \n" + contenuTabValeurs);
                do
                {
                    MethodesProgram.LireEntier("Quelle valeur cherchez-vous ?", out valeur);
                    MethodesProgram.TrouveEtCompteOccurences(tValeurs, valeur, out placesOccurences, out trouve, out nbOccurrences);
                    MethodesProgram.concateneTableau(placesOccurences, out contenuPlacesOccurences);

                    Console.WriteLine("Le nombre " + valeur + " se trouve " + nbOccurrences + " fois dans le tableau.");
                    Console.WriteLine("Elle se trouve aux places : \n" + contenuPlacesOccurences);

                    Console.WriteLine("Voulez vous recommencer pour une autre valeur dans le meme tableau ? (oui - espace, non - autre touche)");
                    recommencerMeme = Console.ReadLine();

                } while (recommencerMeme == " ");
           
                Console.WriteLine("Voulez vous recommencer pour un autre tableau ? (oui - espace, non - autre touche)");
                recommencer = Console.ReadLine();
            } while (recommencer == " ");
        }

        
    }
}
