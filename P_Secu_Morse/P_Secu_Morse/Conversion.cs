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
        string inputNumber = "";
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
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    inputNumber = Console.ReadLine();
                    BaseToDecimal(inputNumber, 2);
                    break;
                case 5:
                    baseChoisi = "Octal";
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    inputNumber = Console.ReadLine();
                    BaseToDecimal(inputNumber, 8);
                    break;
                case 6:
                    baseChoisi = "Hexadecimal";
                    Console.Write($"Entrez un nombre {baseChoisi}: ");
                    inputNumber = Console.ReadLine();
                    BaseToDecimal(inputNumber, 16);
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
    

    static void BaseToDecimal(string numbers, int baseX)
    {
        int result = 0;
        int counter = 0;
        
        if (string.IsNullOrEmpty(numbers))
        {
            Console.WriteLine("Result: 0");
            return;
        }
        
        numbers = numbers.ToUpper();
        
        for (int i = numbers.Length - 1; 0 <= i; i--)
        {
            int digits = (numbers[i] - '0');
            int values = char.ToUpper(numbers[i]);


            if (baseX == 2)
            {
                if (digits < 0 || digits >= 2)
                {
                    Console.WriteLine("Valeur invalide reesayez");
                    return;
                }
            }
            
            if(values >= 'A' && values <= 'F')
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