/***********************************************************************************************************************
 * Programme Conversion.cs                                                                                             *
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
/// Classe permettant de convertir des nombres entiers positifs entre différentes bases numériques.
/// </summary>
public class Conversion
{
    /// <summary>
    /// Affiche le sous-menu du convertisseur de bases et lance la conversion choisie par l'utilisateur.
    /// </summary>
    public static void Convertion()
    {
        char reponse;        // Touche saisie par l'utilisateur pour continuer ou quitter
        int choise;          // Choix de l'option dans le sous-menu
        int choiseNumber;    // Nombre décimal saisi par l'utilisateur
        string inputNumber;  // Nombre saisi sous forme de texte (binaire, octal ou hexadécimal)

        // Boucle principale du sous-menu jusqu'à ce que l'utilisateur appuie sur Q
        do
        {
            Console.Clear();

            Console.WriteLine("=== Convertisseur de bases ===");
            Console.WriteLine("1. Décimal > Binaire");
            Console.WriteLine("2. Décimal > Octal");
            Console.WriteLine("3. Décimal > Hexadecimal");
            Console.WriteLine("4. Binaire > Décimal");
            Console.WriteLine("5. Octal > Décimal");
            Console.WriteLine("6. Hexadecimal > Décimal");

            Console.Write("Veuillez entrer votre choix : ");
            int.TryParse(Console.ReadLine(), out choise);

            // Exécution de la conversion correspondant au choix de l'utilisateur
            switch (choise)
            {
                case 1:
                    choiseNumber = DemanderDecimal();
                    DecimalToBaseB(choiseNumber, 2);
                    break;
                case 2:
                    choiseNumber = DemanderDecimal();
                    DecimalToBaseB(choiseNumber, 8);
                    break;
                case 3:
                    choiseNumber = DemanderDecimal();
                    DecimalToBaseB(choiseNumber, 16);
                    break;
                case 4:
                    inputNumber = DemanderNombreEnBase("Binaire", 2);
                    BaseToDecimal(inputNumber, 2);
                    break;
                case 5:
                    inputNumber = DemanderNombreEnBase("Octal", 8);
                    BaseToDecimal(inputNumber, 8);
                    break;
                case 6:
                    inputNumber = DemanderNombreEnBase("Hexadecimal", 16);
                    BaseToDecimal(inputNumber, 16);
                    break;
                default:
                    // Cas où le choix ne correspond à aucune option valide
                    Console.WriteLine("Choix invalide.");
                    break;
            }

            Console.WriteLine("\nAppuyer sur Q pour quitter");
            reponse = Console.ReadKey().KeyChar;
        } while (char.ToUpper(reponse) != 'Q');
    }

    /// <summary>
    /// Demande à l'utilisateur de saisir un entier décimal positif valide.
    /// </summary>
    /// <returns>Le nombre entier positif saisi.</returns>
    static int DemanderDecimal()
    {
        bool valueOk;  // Indique si la saisie est bien un entier
        int nombre;    // Valeur entière convertie depuis la saisie

        // Redemande tant que la saisie n'est pas un entier positif
        do
        {
            Console.Write("Entrez un nombre décimal : ");
            valueOk = int.TryParse(Console.ReadLine(), out nombre);

            // Vérifie que la conversion a réussi et que le nombre n'est pas négatif
            if (!valueOk || nombre < 0)
            {
                Console.WriteLine("Valeur invalide, entrez un entier positif.");
            }
        } while (!valueOk || nombre < 0);

        return nombre;
    }

    /// <summary>
    /// Demande à l'utilisateur de saisir un nombre valide dans la base donnée.
    /// </summary>
    /// <param name="nomBase">Le nom de la base affiché à l'utilisateur.</param>
    /// <param name="baseX">La valeur numérique de la base (2, 8 ou 16).</param>
    /// <returns>La chaîne représentant le nombre valide saisi.</returns>
    static string DemanderNombreEnBase(string nomBase, int baseX)
    {
        string input;    // Chaîne saisie par l'utilisateur
        bool estValide;  // Indique si la saisie est valide dans la base demandée

        // Redemande tant que le nombre n'est pas valide dans la base choisie
        do
        {
            Console.Write($"Entrez un nombre {nomBase} : ");
            input = Console.ReadLine() ?? "";
            estValide = EstValidePourBase(input, baseX);

            // Affiche un message d'erreur si au moins un caractère est invalide
            if (!estValide)
            {
                Console.WriteLine($"Valeur invalide pour la base {baseX}, réessayez.");
            }
        } while (!estValide);

        return input;
    }

    /// <summary>
    /// Vérifie si tous les caractères d'une chaîne correspondent à des chiffres valides dans une base donnée.
    /// </summary>
    /// <param name="numbers">La chaîne à vérifier.</param>
    /// <param name="baseX">La base numérique de référence (2, 8 ou 16).</param>
    /// <returns>True si la chaîne est valide pour cette base, sinon False.</returns>
    static bool EstValidePourBase(string numbers, int baseX)
    {
        // Rejette immédiatement une chaîne vide ou nulle
        if (string.IsNullOrEmpty(numbers))
        {
            return false;
        }

        numbers = numbers.ToUpper();

        // Vérifie chaque caractère un par un
        foreach (char c in numbers)
        {
            int valeur;  // Valeur numérique du caractère courant

            // Convertit un chiffre '0'-'9' en valeur 0-9
            if (c >= '0' && c <= '9')
            {
                valeur = c - '0';
            }
            // Convertit une lettre hexadécimale 'A'-'F' en valeur 10-15
            else if (c >= 'A' && c <= 'F')
            {
                valeur = c - 'A' + 10;
            }
            // Tout autre caractère est invalide
            else
            {
                return false;
            }

            // Chaque chiffre doit être strictement inférieur à la base
            if (valeur >= baseX)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Convertit un entier décimal positif vers une base cible par divisions successives et affiche le résultat.
    /// </summary>
    /// <param name="number">Le nombre décimal positif à convertir.</param>
    /// <param name="baseX">La base cible (2, 8 ou 16).</param>
    static void DecimalToBaseB(int number, int baseX)
    {
        string chars = "0123456789ABCDEF";  // Symboles possibles jusqu'à la base 16
        string result = "";                 // Chaîne qui accumule le résultat converti

        // Cas particulier : le nombre 0 s'écrit toujours "0" dans toutes les bases
        if (number == 0)
        {
            Console.WriteLine("Result: 0");
            return;
        }

        // Divisions successives par la base cible en ajoutant chaque reste au début du résultat
        while (number > 0)
        {
            int remainder = number % baseX;  // Reste de la division entière
            result = chars[remainder] + result;
            number /= baseX;
        }

        Console.WriteLine($"Result: {result}");
    }

    /// <summary>
    /// Convertit un nombre exprimé dans une base donnée vers le système décimal et affiche le résultat.
    /// </summary>
    /// <param name="numbers">Le nombre valide sous forme de chaîne.</param>
    /// <param name="baseX">La base source (2, 8 ou 16).</param>
    static void BaseToDecimal(string numbers, int baseX)
    {
        int result = 0;   // Résultat final en base 10
        int counter = 0;  // Puissance courante de la base (exposant)

        // Si la chaîne est vide, retourne 0 par sécurité
        if (string.IsNullOrEmpty(numbers))
        {
            Console.WriteLine("Result: 0");
            return;
        }

        numbers = numbers.ToUpper();

        // Parcours de droite à gauche en multipliant chaque chiffre par la puissance de la base
        for (int i = numbers.Length - 1; 0 <= i; i--)
        {
            int digits = numbers[i] - '0';  // Valeur numérique du caractère courant
            char values = numbers[i];       // Caractère courant en majuscule

            // Conversion des lettres hexadécimales A-F en valeurs 10-15
            if (values >= 'A' && values <= 'F')
            {
                switch (values)
                {
                    case 'A':
                        digits = 10;
                        break;
                    case 'B':
                        digits = 11;
                        break;
                    case 'C':
                        digits = 12;
                        break;
                    case 'D':
                        digits = 13;
                        break;
                    case 'E':
                        digits = 14;
                        break;
                    case 'F':
                        digits = 15;
                        break;
                }
            }

            result += digits * Convert.ToInt32(Math.Pow(baseX, counter));
            counter++;
        }

        Console.WriteLine($"Result: {result}");
    }
}
