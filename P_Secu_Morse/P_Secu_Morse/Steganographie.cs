/***********************************************************************************************************************
 * Programme Steganographie.cs                                                                                         *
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

using System.Text;

namespace P_Secu_Morse;

/// <summary>
/// Classe permettant de cacher (encoder) et d'extraire (décoder) un message secret en Morse dans un texte porteur.
/// </summary>
public class Steganographie
{
    const char MARKER_POINT = '\u200B';          // ZERO WIDTH SPACE : représente le point (.)
    const char MARKER_TIRET = '\u200C';          // ZERO WIDTH NON-JOINER : représente le tiret (-)
    const char MARKER_LETTRE = '\u200D';         // ZERO WIDTH JOINER : séparateur de lettres
    const char MARKER_MOT = '\u2060';            // WORD JOINER : séparateur de mots
    const string CHEMIN_FICHIER = "stegano.txt"; // Nom du fichier UTF-8 de sortie / d'entrée

    /// <summary>
    /// Affiche le sous-menu de stéganographie permettant d'encoder ou de décoder un message.
    /// </summary>
    public static void AffichageDeMenu()
    {
        int choise;    // Choix de l'option dans le sous-menu
        char reponse;  // Touche saisie par l'utilisateur pour continuer ou quitter

        // Boucle du sous-menu jusqu'à ce que l'utilisateur appuie sur Q
        do
        {
            Console.Clear();

            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");

            Console.Write("Veuillez entrer votre choix : ");
            int.TryParse(Console.ReadLine(), out choise);

            // Exécution de l'action choisie par l'utilisateur
            switch (choise)
            {
                case 1:
                    Encode();
                    break;
                case 2:
                    Decode();
                    break;
                default:
                    // Cas où le choix saisi n'existe pas dans le sous-menu
                    Console.WriteLine("Choix invalide.");
                    break;
            }

            Console.WriteLine("\nAppuyer sur Q pour quitter");
            reponse = Console.ReadKey().KeyChar;
        } while (char.ToUpper(reponse) != 'Q');
    }

    /// <summary>
    /// Demande un texte porteur et un message secret, encode le secret en marqueurs invisibles et sauvegarde en UTF-8.
    /// </summary>
    static void Encode()
    {
        string messagePorteur;      // Texte visible dans lequel le secret sera caché
        string messageAvantMorse;   // Message secret en clair saisi par l'utilisateur
        string messageCachee = "";  // Suite des marqueurs Unicode invisibles
        string messageEnMorse;      // Message secret traduit en code Morse
        string resultat = "";       // Texte porteur combiné avec les marqueurs invisibles

        Console.Clear();

        Console.Write("Texte porteur (ce que l'on verra) : ");
        messagePorteur = Console.ReadLine() ?? "";

        // Vérifie que le texte porteur n'est pas vide
        if (string.IsNullOrEmpty(messagePorteur))
        {
            Console.WriteLine("Erreur : le texte porteur ne peut pas être vide.");
            return;
        }

        Console.Write("Message secret à cacher (A-Z et espace) : ");
        messageAvantMorse = Console.ReadLine() ?? "";

        // Vérifie que le message secret n'est pas vide
        if (string.IsNullOrEmpty(messageAvantMorse))
        {
            Console.WriteLine("Erreur : le message secret ne peut pas être vide.");
            return;
        }

        // Vérifie que le message secret ne contient que des lettres A-Z (sans accents) et des espaces
        foreach (char c in messageAvantMorse.ToUpper())
        {
            if (!((c >= 'A' && c <= 'Z') || c == ' '))
            {
                Console.WriteLine("Erreur : le message secret doit contenir uniquement des lettres A-Z et des espaces.");
                return;
            }
        }

        // Conversion du secret en Morse puis suppression des espaces superflus autour des '/'
        messageEnMorse = Convert_Morse.ConvertToMorse(messageAvantMorse);
        messageEnMorse = messageEnMorse.Replace(" /", "/").Replace("/ ", "/");

        // Remplacement de chaque symbole Morse par son marqueur Unicode invisible
        foreach (char c in messageEnMorse)
        {
            switch (c)
            {
                case '.':
                    messageCachee += MARKER_POINT;
                    break;
                case '-':
                    messageCachee += MARKER_TIRET;
                    break;
                case ' ':
                    messageCachee += MARKER_LETTRE;
                    break;
                case '/':
                    messageCachee += MARKER_MOT;
                    break;
            }
        }

        // Vérifie que le texte porteur est assez long pour accueillir tous les marqueurs invisibles
        if (messagePorteur.Length < messageCachee.Length)
        {
            Console.WriteLine($"Erreur : le texte porteur est trop court ({messagePorteur.Length} caractères, minimum {messageCachee.Length} nécessaires).");
            return;
        }

        // Insertion d'un marqueur invisible après chaque caractère du texte porteur tant qu'il en reste
        for (int i = 0; i < messagePorteur.Length; i++)
        {
            resultat += messagePorteur[i];

            if (i < messageCachee.Length)
            {
                resultat += messageCachee[i];
            }
        }

        // Sauvegarde du texte stéganographié dans le fichier en UTF-8
        File.WriteAllText(CHEMIN_FICHIER, resultat, Encoding.UTF8);
        Console.WriteLine($"Le texte avec stéganographie a été sauvegardé dans : {Path.GetFullPath(CHEMIN_FICHIER)}");
    }

    /// <summary>
    /// Lit le fichier UTF-8 stéganographié, extrait les marqueurs invisibles et affiche le message secret décodé.
    /// </summary>
    static void Decode()
    {
        string texteStegano;        // Contenu complet lu depuis le fichier stegano.txt
        string messageEnMorse = ""; // Code Morse reconstruit à partir des marqueurs invisibles
        string messageDecode;       // Message secret final décodé en texte clair

        Console.Clear();

        // Vérifie que le fichier existe avant d'essayer de le lire
        if (!File.Exists(CHEMIN_FICHIER))
        {
            Console.WriteLine($"Erreur : le fichier \"{CHEMIN_FICHIER}\" n'existe pas.");
            return;
        }

        texteStegano = File.ReadAllText(CHEMIN_FICHIER, Encoding.UTF8);

        // Extraction des marqueurs invisibles et reconversion en symboles Morse
        foreach (char c in texteStegano)
        {
            switch (c)
            {
                case MARKER_POINT:
                    messageEnMorse += ".";
                    break;
                case MARKER_TIRET:
                    messageEnMorse += "-";
                    break;
                case MARKER_LETTRE:
                    messageEnMorse += " ";
                    break;
                case MARKER_MOT:
                    messageEnMorse += " / ";
                    break;
            }
        }

        // Si aucun marqueur invisible n'a été détecté, signale l'absence de message caché
        if (string.IsNullOrEmpty(messageEnMorse))
        {
            Console.WriteLine("Aucun message caché détecté dans ce fichier.");
            return;
        }

        // Traduction du Morse extrait en texte lisible
        messageDecode = Convert_Morse.ConvertFromMorse(messageEnMorse);
        Console.WriteLine($"Message caché extrait : {messageDecode}");
    }
}
