/***********************************************************************************************************************
 * Programme Convert_Morse.cs                                                                                          *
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
/// Classe permettant de convertir du texte (A-Z et espaces) en code Morse et inversement.
/// </summary>
public class Convert_Morse
{
    // Table de correspondance des lettres A à Z en code Morse
    static string[] tabMorse =
    {
        ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
        "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
        "..-", "...-", ".--", "-..-", "-.--", "--.."
    };

    /// <summary>
    /// Affiche l'interface console du convertisseur de texte en code Morse.
    /// </summary>
    public static void AffichageDeConvertisseur()
    {
        char reponse;      // Touche saisie par l'utilisateur pour continuer ou quitter
        string userInput;  // Mot ou phrase saisi par l'utilisateur

        // Boucle permettant d'effectuer plusieurs conversions jusqu'à l'appui sur Q
        do
        {
            Console.Clear();

            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.Write("Entrez un mot ou une phrase (sans accents, lettres A-Z) : ");
            userInput = Console.ReadLine() ?? "";

            Console.WriteLine("Résultat en Morse : " + ConvertToMorse(userInput));

            Console.WriteLine("\nAppuyer sur Q pour quitter");
            reponse = Console.ReadKey().KeyChar;
        } while (char.ToUpper(reponse) != 'Q');
    }

    /// <summary>
    /// Convertit une chaîne de texte (lettres A-Z et espaces) en code Morse.
    /// </summary>
    /// <param name="text">Le texte en clair à convertir.</param>
    /// <returns>La chaîne traduite en code Morse (espaces représentés par '/').</returns>
    public static string ConvertToMorse(string text)
    {
        string result = "";  // Chaîne qui accumule le résultat en code Morse

        text = text.ToUpper();

        // Parcours de chaque caractère du texte saisi
        foreach (char c in text)
        {
            // Si le caractère est une lettre de A à Z, ajoute son équivalent Morse
            if (c >= 'A' && c <= 'Z')
            {
                result += tabMorse[c - 'A'] + " ";
            }
            // Si le caractère est un espace, ajoute le séparateur de mots '/'
            else if (c == ' ')
            {
                result += "/ ";
            }
            // Les autres caractères (accents, chiffres, ponctuation) sont ignorés sans erreur
        }

        return result.TrimEnd();
    }

    /// <summary>
    /// Convertit une chaîne en code Morse vers du texte en majuscules.
    /// </summary>
    /// <param name="morse">Le code Morse à décoder (codes séparés par des espaces, mots par '/').</param>
    /// <returns>Le texte décodé en majuscules.</returns>
    public static string ConvertFromMorse(string morse)
    {
        string result = "";  // Texte décodé final
        string[] tokens = morse.Split(' ', StringSplitOptions.RemoveEmptyEntries);  // Liste des symboles Morse

        // Parcours de chaque code Morse extrait
        foreach (string token in tokens)
        {
            // Le symbole '/' représente un espace entre deux mots
            if (token == "/")
            {
                result += " ";
            }
            // Sinon, recherche la lettre correspondante dans la table Morse
            else
            {
                for (int i = 0; i < tabMorse.Length; i++)
                {
                    // Lorsque le code correspond, reconstruit la lettre à partir de son indice
                    if (tabMorse[i] == token)
                    {
                        result += (char)('A' + i);
                        break;
                    }
                }
            }
        }

        return result;
    }
}
