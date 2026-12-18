using System;
using System.Collections.Generic;



namespace LifeRPG

{
    public class Sklep
    {
        public static void OtworzSklep(Statystyki staty)
        {
            Console.WriteLine("Witaj w sklepie! Co chciałbyś kupić?");
            Console.WriteLine("1. Odcinek serialu / godzina grania bez wyrzutów sumienia (50 zł)");
            Console.WriteLine("2. Kawa na mieście / mały cheat meal (100 zł)");
            Console.WriteLine("3. Nowa książka lub gra (300 zł)");
            Console.WriteLine("4. Wyjdź ze sklepu");

            while (true)
            {
                Console.Write("Wybierz opcję (1-4): ");
                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        KupNagrode(staty, "Odcinek serialu / godzina grania bez wyrzutów sumienia", 50);
                        break;
                    case "2":
                        KupNagrode(staty, "Kawa na mieście / mały cheat meal", 100);
                        break;
                    case "3":
                        KupNagrode(staty, "Nowa książka lub gra", 300);
                        break;
                    case "4":
                        Console.WriteLine("Opuszczasz sklep.");
                        return;
                    default:
                        Console.WriteLine("Nieprawidłowy wybór. Spróbuj ponownie.");
                        break;
                }
            }
        }
        private static void KupNagrode(Statystyki staty, string nagroda, int koszt)
        {
            if (staty.Zloto >= koszt)
            {
                staty.Zloto -= koszt;
                Console.WriteLine($"Kupiłeś {nagroda} za {koszt} zł. Pozostało Ci {staty.Zloto} zł.");
            }
            else
            {
                Console.WriteLine($"Nie masz wystarczająco złota na zakup {nagroda}. Potrzebujesz {koszt - staty.Zloto} zł więcej.");
            }
        }
    }
}