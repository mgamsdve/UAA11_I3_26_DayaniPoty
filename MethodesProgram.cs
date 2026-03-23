using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UAA11_I3_26_DayaniPoty
{
    public static class MethodesProgram
    {
        public static void LireEntier(
            string question, // question affichee a l'utilisateur
            out int resultat) // entier valide saisi par l'utilisateur
        {

            do
            {
                Console.WriteLine(question);
            }
            while (!int.TryParse(Console.ReadLine(), out resultat));
        }

        public static void tableauRandom(
            int nbrValeurs, // nombre de valeurs a placer dans le tableau
            out int[] tValeurs) // tableau genere aleatoirement
        {
            tValeurs = new int[nbrValeurs];
            Random nbrAleatoire = new Random(); // generateur de nombres aleatoires
            for (int Iplace = 0; Iplace < nbrValeurs; Iplace++) // indice de place dans tValeurs
            {
                tValeurs[Iplace] = nbrAleatoire.Next(0, 26);
            }
        }

        public static void concateneTableau(
            int[] tableau, // tableau source a convertir en texte
            out string contenuTableau) // contenu texte du tableau
        {
            contenuTableau = "";

            for (int iPlace = 0; iPlace < tableau.Length; iPlace++) // indice de place dans le tableau source
            {
                contenuTableau += tableau[iPlace] + " ; ";
            }
        }


        public static void TrouveEtCompteOccurences(
            int[] tValeurs, // tableau dans lequel on recherche une valeur
            int valeur, // valeur a rechercher
            out int[] placesOccurences, // tableau des indices des places ou la valeur se trouve
            out bool trouve, // vrai si la valeur se trouve dans le tableau, faux sinon
            out int nbOccurences) // nombre d'occurrences de la valeur
        {
            nbOccurences = 0;
            int iOccurence = 0; // pointeur de place dans le tableau des occurrences

            placesOccurences = new int[tValeurs.Length];
            trouve = false;

            for (int iPlace = 0; iPlace < tValeurs.Length; iPlace++) // pointeur de place dans le tableau des valeurs
            {
                if (tValeurs[iPlace] == valeur)
                {
                    nbOccurences++;
                    trouve = true;
                    placesOccurences[iOccurence] = iPlace;
                    iOccurence++;
                }
            }
            Array.Resize(ref placesOccurences, nbOccurences);
        }
    }
}
