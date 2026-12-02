namespace P_Secu_Morse;

public class Convert_Morse
{
    public static void AffichageDeConvertisseur()
    {
        bool valueOk;
        char reponse = 'A';
        
        do
        {
            
            
            Console.Clear();
        
            string[] userInputArray = new string[99];
        
            Console.Write("=== Convertisseur de texte en code Morse ===\n");
            Console.Write("Entrez un mot ou une phrase (sans accents, lettres A-Z) : ");
            string userInput = Console.ReadLine();
        
            Console.Write("Résultat en Morse : ");

            foreach (char c in userInput)
            {
                ConvertirLettreEnMorse(char.ToUpper(c));
            }
        
            Console.WriteLine("\nAppuyer sur Q pour quitter");
            reponse = Console.ReadKey().KeyChar;
        }while(char.ToUpper(reponse) != 'Q');
    }

    static void ConvertirLettreEnMorse(char number)
    {
        int counter = 0;
        string[] tabMorse =
        {
            ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---",
            "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-",
            "..-", "...-", ".--", "-..-", "-.--", "--.."
        };


        foreach (string c in tabMorse)
        {
            if ((Convert.ToInt32(number) - 65) == counter)
            {
                Console.Write(tabMorse[counter]+ " ");
            }
            else if (Convert.ToInt32(number) == 32)
            {
                Console.Write("/ ");
                number = '0';
            }
            counter++;
        }
        
    }
}