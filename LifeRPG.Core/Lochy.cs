using System;
using System.Collections.Generic;

namespace LifeRPG
{
    public record WynikWalki(
        bool Wygrana,
        bool WszyscyPokonani,
        Boss? Boss,
        IReadOnlyList<string> DziennikWalki,
        string Podsumowanie
    );

    public static class Lochy
    {
        public static IReadOnlyList<Boss> DomyslniBossowie { get; } = new List<Boss>
        {
            new("Strażnik Bramy", 80, 12, 2),
            new("Klucznik za Bramą", 120, 16, 4),
            new("Cień w tunelu", 300, 20, 4),
            new("Strażnik Skarbca", 500, 25, 6),
            new("Władca Lochu", 800, 30, 8),
            new("Ostateczny Władca", 1200, 40, 10)
        };

        public static Boss? PobierzAktualnegoBossa(Statystyki staty)
        {
            if (staty == null || staty.PokonaniBossowie >= DomyslniBossowie.Count)
                return null;

            Boss szablon = DomyslniBossowie[staty.PokonaniBossowie];
            // Tworzymy świeżą kopię, żeby nie mutować listy szablonów przy porażce
            return new Boss(szablon.Nazwa, szablon.MaxHP, szablon.Atak, szablon.Pancerz);
        }

        public static WynikWalki WalczZAktualnymBossem(Statystyki staty)
        {
            var dziennik = new List<string>();

            if (staty == null)
                return new WynikWalki(false, false, null, dziennik, "Brak statystyk gracza.");

            if (staty.PokonaniBossowie >= DomyslniBossowie.Count)
            {
                const string info = "Gratulacje! Pokonałeś wszystkich bossów w lochach!";
                dziennik.Add(info);
                return new WynikWalki(true, true, null, dziennik, info);
            }

            Boss boss = PobierzAktualnegoBossa(staty)!;
            dziennik.Add($"Wchodzisz do lochu. Przeciwnik: {boss.Nazwa} (HP: {boss.HP}, Atak: {boss.Atak}, Pancerz: {boss.Pancerz}).");

            int mojeHp = staty.MaxHP;
            bool wygrana = false;

            while (mojeHp > 0 && boss.HP > 0)
            {
                int obrazeniaGracza = Math.Max(1, staty.AtakBazowy - boss.Pancerz);
                if (Random.Shared.Next(100) < staty.SzansaNaKryt)
                {
                    obrazeniaGracza *= 2;
                    dziennik.Add("Krytyczny cios!");
                }

                boss.HP -= obrazeniaGracza;
                dziennik.Add($"Zadajesz {obrazeniaGracza} obrażeń bossowi. Pozostałe HP: {Math.Max(boss.HP, 0)}.");

                if (boss.HP <= 0)
                {
                    wygrana = true;
                    dziennik.Add($"Pokonałeś bossa {boss.Nazwa}!");
                    break;
                }

                int obrazeniaBossa = Math.Max(boss.Atak - staty.Obrona, 0);
                if (Random.Shared.Next(100) < staty.SzansaNaUnik)
                {
                    obrazeniaBossa = 0;
                    dziennik.Add("Uniknąłeś ataku bossa!");
                }

                mojeHp -= obrazeniaBossa;
                dziennik.Add($"Boss zadaje Ci {obrazeniaBossa} obrażeń. Twoje HP: {Math.Max(mojeHp, 0)}.");

                if (mojeHp <= 0)
                {
                    dziennik.Add("Zostałeś pokonany przez bossa...");
                    break;
                }
            }

            if (wygrana)
            {
                staty.PokonaniBossowie++;
                int nagrodaZloto = 50;
                staty.Zloto += nagrodaZloto;
                string podsumowanie = $"Pokonałeś bossa {boss.Nazwa}! Pokonani bossowie: {staty.PokonaniBossowie}/{DomyslniBossowie.Count}.";
                podsumowanie += $"WYGRAŁEŚ! Pokonałeś bossa ({boss.Nazwa}) i zdobywasz +{nagrodaZloto} zł!";
                return new WynikWalki(true, staty.PokonaniBossowie >= DomyslniBossowie.Count, boss, dziennik, podsumowanie);
            }

            return new WynikWalki(false, false, boss, dziennik, $"Nie udało Ci się pokonać bossa {boss.Nazwa}. Spróbuj ponownie!");
        }
    }

}