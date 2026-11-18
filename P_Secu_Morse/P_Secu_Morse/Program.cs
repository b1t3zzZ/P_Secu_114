namespace P_Secu_Morse;

class Program
{
    static void Main(string[] args)
    {
        string[] userInputArray = new string[99];
        
        Console.Write("=== Convertisseur de texte en code Morse ===\n");
        Console.Write("Entrez un mot ou une phrase (sans accents, lettres A-Z) : ");
        string userInput = Console.ReadLine();
        
        Console.Write("Résultat en Morse : ");

        foreach (char c in userInput)
        {
            ConvertirLettreEnMorse(char.ToUpper(c));
        }
        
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
            
            if (Convert.ToInt32(number) == counter)
            {
                Console.WriteLine(tabMorse[counter]);
            }
            counter++;
        }
        
    }
}