/***********************************************************************************************************************
 * Programme Program.cs                                                                                                *
 *                                                                                                                     *
 * Lieu   : ETML - Section Informatique                                                                                *
 * Auteur : Maksym Tsybulevskyi                                                                                        *
 * Date   : 21.12.2026                                                                                                 *
 *                                                                                                                     *
 * Modifications                                                                                                       *
 *    Auteur  : Maksym Tsybulevskyi                                                                                    *
 *    Version : 1                                                                                                      *
 *    Date    : 21.12.2026                                                                                             *
 *    Raisons : Finalisation, Commentaires                                                                             *
 *                                                                                                                     *
 * ********************************************************************************************************************/

namespace P_Secu_Morse;

/// <summary>
/// Classe principale gérant l'affichage du menu Couteau Suisse et le lancement des différents utilitaires.
/// </summary>
class Program
{
    /// <summary>
    /// Point d'entrée du programme console.
    /// </summary>
    /// <param name="args">Arguments éventuels de la ligne de commande.</param>
    static void Main(string[] args)
    {
        bool continuer = true;  // Indique si le programme doit rester dans la boucle principale

        // Boucle du menu principal jusqu'à ce que l'utilisateur choisisse de quitter
        do
        {
            bool valueOk;  // Indique si la saisie utilisateur est bien un nombre entier
            int choise;    // Numéro de l'outil choisi par l'utilisateur

            Console.Clear();

            Console.WriteLine("=== Couteau Suisse - Utilitaires ===");
            Console.WriteLine("1. Convertir du texte en code Morse");
            Console.WriteLine("2. Convertir des nombres entre différentes bases (Décimal <> Binaire, Octal, Hexadecimal)");
            Console.WriteLine("3. Stéganographie");
            Console.WriteLine("0. Quitter");
            Console.Write("Veuillez entrer votre choix : ");
            valueOk = int.TryParse(Console.ReadLine(), out choise);

            // Vérifie que l'utilisateur a bien saisi un nombre entier
            if (!valueOk)
            {
                Console.WriteLine("Choix invalide. Appuyez sur une touche pour continuer...");
                Console.ReadKey();
            }
            else
            {
                // Lance l'outil correspondant au choix ou quitte le programme
                switch (choise)
                {
                    case 1:
                        Convert_Morse.AffichageDeConvertisseur();
                        break;
                    case 2:
                        Conversion.Convertion();
                        break;
                    case 3:
                        Steganographie.AffichageDeMenu();
                        break;
                    case 0:
                        continuer = false;
                        break;
                    default:
                        // Cas où le nombre saisi ne correspond à aucun outil
                        Console.WriteLine("Choix invalide. Appuyez sur une touche pour continuer...");
                        Console.ReadKey();
                        break;
                }
            }
        } while (continuer);
    }
}
