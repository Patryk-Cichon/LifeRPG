using System;

namespace LifeRPG

{
    public class Lochy
    {
        public static void Wejdz(Statystyki staty)
        {
        Boss StrażnikBramy=new Boss("Strażnik Bramy", 80, 12,2);

        if (staty.PokonaniBossowie >= 1)
        {
            Console.WriteLine("Strażnik Bramy jest już pokonany!");
            return;
        }

        int mojeHP = staty.MaxHP;
        Console.WriteLine("Wchodzisz do lochu");


        Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
        Console.ReadKey();
        Console.Clear();

        while (mojeHP > 0 && StrażnikBramy.HP>0)
            {
                int obrazenia = Math.Max(1, staty.AtakBazowy-StrażnikBramy.Pancerz);

                if (Random.Shared.Next(100) < staty.SzansaNaKryt)
                {
                    obrazenia=(int)Math.Round(obrazenia*1.5);
                    Console.WriteLine($"Krytyk! Zadajesz {obrazenia} obrażeń.");
                }
                else
                {
                    Console.WriteLine($"Zadajesz {obrazenia} obrażeń.");
                }
                StrażnikBramy.HP -= obrazenia;
                if (StrażnikBramy.HP <= 0) break;

                if (Random.Shared.Next(100) < staty.SzansaNaUnik)
                {
                    Console.WriteLine("Unik! Omijasz cios Strażnika Bramy.");
                }
                else
                {
                    int ciosBossa = Math.Max(1, StrażnikBramy.Atak-staty.Obrona);
                    mojeHP-= ciosBossa;
                    Console.WriteLine($"Strażnik Bramy zadaje ci {ciosBossa}. Twoje HP: {mojeHP}/{staty.MaxHP}");
                }
            }
        if (mojeHP > 0)
        {
        staty.PokonaniBossowie = Math.Max(staty.PokonaniBossowie, 1);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nZWYCIĘSTWO! Pokonałeś Strażnika Bramy!");
        Console.ResetColor();
        }
        else
        {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nPORAŻKA! Strażnik Bramy Cię pokonał. Podbij statystyki i wróć!");
        Console.ResetColor();
        }
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
        Console.ReadKey();
        Console.Clear();

        }

    }
}