using System;
using System.Collections.Generic;


namespace LifeRPG

{
    public class Lochy
    {
        public static void Wejdz(Statystyki staty)
        {
            List<Boss> bossowie = new List<Boss>
            {
                new Boss("Strażnik Bramy", 80, 12, 2),
                new Boss("Klucznik za Bramą", 120, 16, 4),
                new Boss("Cień w tunelu", 300, 20, 4),
                new Boss("Strażnik Skarbca", 500, 25, 6),
                new Boss("Władca Lochu", 800, 30, 8),
                new Boss("Ostateczny Władca", 1200, 40, 10)
            };
        if (staty.PokonaniBossowie >= bossowie.Count)
        {
            Console.WriteLine("Gratulacje! Pokonałeś wszystkich bossów w lochach!");
            return;
        }

        Boss aktualnyBoss = bossowie[staty.PokonaniBossowie];
        Console.WriteLine($"Wchodzisz do lochu Przeciwnik: {aktualnyBoss.Nazwa} (HP: {aktualnyBoss.HP}, Atak: {aktualnyBoss.Atak}, Pancerz: {aktualnyBoss.Pancerz})");
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby rozpocząć walkę...");
        Console.ReadKey();
        bool wygrana = WalczZBossem(staty, aktualnyBoss);
        if (wygrana)
        {
            staty.PokonaniBossowie++;
            Console.WriteLine($"Pokonałeś bossa {aktualnyBoss.Nazwa}! Liczba pokonanych bossów: {staty.PokonaniBossowie}");
        }
        else
        {
            Console.WriteLine($"Nie udało Ci się pokonać bossa {aktualnyBoss.Nazwa}. Spróbuj ponownie!");
        }
        }

        private static bool WalczZBossem(Statystyki staty, Boss boss)
        {
            int mojeHP=staty.MaxHP;
            while (mojeHP > 0 && boss.HP > 0)
            {
                // Gracz atakuje
                int obrazeniaGracza = Math.Max(1, staty.AtakBazowy - boss.Pancerz);
                if (Random.Shared.Next(100) < staty.SzansaNaKryt)
                {
                    obrazeniaGracza *= 2; // Podwójne obrażenia przy krytyku
                    Console.WriteLine("Krytyczny cios!");
                }
                boss.HP -= obrazeniaGracza;
                Console.WriteLine($"Zadajesz {obrazeniaGracza} obrażeń bossowi. Jego pozostałe HP: {Math.Max(boss.HP, 0)}");

                if (boss.HP<= 0)
                {
                    Console.WriteLine($"Pokonałeś bossa {boss.Nazwa}!");
                    return true;
                }

                // Boss atakuje
                int obrazeniaBossa = Math.Max(boss.Atak - staty.Obrona, 0);
                if (Random.Shared.Next(100) < staty.SzansaNaUnik)
                {
                    obrazeniaBossa = 0; // Uniknięcie ataku
                    Console.WriteLine("Uniknąłeś ataku bossa!");
                }
                mojeHP -= obrazeniaBossa;
                Console.WriteLine($"Boss zadaje Ci {obrazeniaBossa} obrażeń. Twoje pozostałe HP: {Math.Max(mojeHP, 0)}");

                if (mojeHP <= 0)
                {
                    Console.WriteLine("Zostałeś pokonany przez bossa...");
                    return false;
                }
            
            }
            return mojeHP > 0;
        }
    }
}
