namespace P_Secu_Morse;

public class Conversion
{
    public static void Convertion()
    {
        string baseChoisi = null;
        bool valueOk;
        char reponse = 'A';
        int choise;
        int choiseNumber;
        bool valueNumbereOk;
        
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
            valueOk = int.TryParse(Console.ReadLine(), out choise);
            
            
            switch (choise)
            {
                case 1:
                    baseChoisi = "décimal";
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    valueNumbereOk = int.TryParse(Console.ReadLine(), out choiseNumber);
                    DecimalToBaseB(choiseNumber, 2);
                    
                    break;
                case 2:
                    baseChoisi = "décimal";
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    valueNumbereOk = int.TryParse(Console.ReadLine(), out choiseNumber);
                    DecimalToBaseB(choiseNumber, 8);
                    break;
                case 3:
                    baseChoisi = "décimal";
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    valueNumbereOk = int.TryParse(Console.ReadLine(), out choiseNumber);
                    DecimalToBaseB(choiseNumber, 16);
                    break;
                case 4:
                    baseChoisi = "Binaire";
                    Console.WriteLine($"Entrez un nombre {baseChoisi}: ");
                    
                    break;
                case 5:
                    baseChoisi = "Octal";
                    Console.WriteLine($"Entrez un nombre {baseChoisi}: ");
                    
                    break;
                case 6:
                    baseChoisi = "Hexadecimal";
                    Console.WriteLine($"Entrez un nombre {baseChoisi}: ");
                    
                    
                    valueNumbereOk = int.TryParse(Console.ReadLine(), out choiseNumber);
                    BaseToDecimal(choiseNumber, 16);
                    
                    break;
            }
            
            Console.WriteLine("\nAppuyer sur Q pour quitter");
            reponse = Console.ReadKey().KeyChar;
        } while (char.ToUpper(reponse) != 'Q');
    }

    static void DecimalToBaseB(int number, int baseX)
    {
        string chars = "0123456789ABCDEF";
        string result = "";
        
        if (number == 0)
        {
            Console.WriteLine("Result: 0");
            return;
        }

        while (number > 0)
        {
            int remainder = number % baseX;
            
            result = chars[remainder] + result;
            
            number /= baseX;
        }

        Console.WriteLine($"Result: {result}");
    }
    

    static void BaseToDecimal(int number, int baseX)
    {
        
        
        
    }
}