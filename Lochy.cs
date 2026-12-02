using System;

namespace LifeRPG

{
    public class Lochy
    {
        public static void Wejdz(Statystyki staty)
        {
        Boss aktualnyBoss;
        int docelowyPostep;

        if (staty.PokonaniBossowie == 0)
        {
            aktualnyBoss = new Boss("Strażnik Bramy", 80, 12, 2);
            docelowyPostep = 1;
            Console.WriteLine("Stoisz przed Bramą. Przed nią stoi wielki człowiek. Bez chwili namysłu atakujesz go.");
        }
        else if (staty.PokonaniBossowie == 1)
        {
            aktualnyBoss = new Boss("Klucznik za Bramą", 120, 16, 4);
            docelowyPostep = 2;
        }
        else if (staty.PokonaniBossowie == 2)
        {
            aktualnyBoss = new Boss("Cień w tunelu",300,20,4);
            docelowyPostep = 3;

        }
        else if (staty.PokonaniBossowie == 3)
        {
            aktualnyBoss = new Boss("Strażnik Skarbca", 500, 25, 6);
            docelowyPostep = 4;
        }
        else if (staty.PokonaniBossowie == 4)
        {
            aktualnyBoss = new Boss("Władca Lochu", 800, 30, 8);
            docelowyPostep = 5;
        }
        else if (staty.PokonaniBossowie == 5)
        {
            aktualnyBoss = new Boss("Ostateczny Władca", 1200, 40, 10);
            docelowyPostep = 6;
        }
        else
        {
            Console.WriteLine("\nWszyscy bossowie w tym lochu są już pokonani!");
            Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
            Console.ReadKey();
            Console.Clear();
            return;
        }

        int mojeHP = staty.MaxHP;
        Console.WriteLine($"Wchodzisz do lochu Przeciwnik: {aktualnyBoss.Nazwa} (HP: {aktualnyBoss.MaxHP}, Atak: {aktualnyBoss.Atak}, Pancerz: {aktualnyBoss.Pancerz})");
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
        Console.ReadKey();
    

        while (mojeHP > 0 && aktualnyBoss.HP>0)
            {
                int obrazenia = Math.Max(1, staty.AtakBazowy-aktualnyBoss.Pancerz);

                if (Random.Shared.Next(100) < staty.SzansaNaKryt)
                {
                    obrazenia=(int)Math.Round(obrazenia*1.5);
                    Console.WriteLine($"Krytyk! Zadajesz {obrazenia} obrażeń.");
                }
                else
                {
                    Console.WriteLine($"Zadajesz {obrazenia} obrażeń.");
                }
                aktualnyBoss.HP -= obrazenia;
                if (aktualnyBoss.HP <= 0) break;

                if (Random.Shared.Next(100) < staty.SzansaNaUnik)
                {
                    Console.WriteLine("Unik! Omijasz cios Strażnika Bramy.");
                }
                else
                {
                    int ciosBossa = Math.Max(1, aktualnyBoss.Atak-staty.Obrona);
                    mojeHP-= ciosBossa;
                    Console.WriteLine($"{aktualnyBoss.Nazwa} zadaje ci {ciosBossa}. Twoje HP: {mojeHP}/{staty.MaxHP}");
                }
            }
        if (mojeHP > 0)
        {
        staty.PokonaniBossowie = Math.Max(staty.PokonaniBossowie, docelowyPostep);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nZWYCIĘSTWO! Pokonałeś {aktualnyBoss.Nazwa}!");
        Console.ResetColor();
        staty.PokonaniBossowie = Math.Max(staty.PokonaniBossowie, docelowyPostep);
        }
        else
        {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nPORAŻKA! {aktualnyBoss.Nazwa} Cię pokonał. Podbij statystyki i wróć!");
        Console.ResetColor();
    }
        Console.ReadKey();
        Console.Clear();
        }

    }
}