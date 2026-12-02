namespace P_Secu_Morse;

class Program
{
    static void Main(string[] args)
    {
        do
        {
            Console.Clear();
            
            bool valueOk;
            int choise;
        
            Console.WriteLine("=== Couteau Suisse - Utilitaires ===");
            Console.WriteLine("1. Convertir du texte en code Morse");
            Console.WriteLine("2. Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal)");
            Console.WriteLine("3. (à venir)");
            Console.Write("Veuillez entrer votre choix : ");
            valueOk = int.TryParse(Console.ReadLine(), out choise);
            switch (choise)
            {
                case 1:
                    Convert_Morse.AffichageDeConvertisseur();
                    break;
                case 2:
                    Conversion.Convertion();
                    break;
                case 3:
                    break;
            }

        }while(true);
    }
}