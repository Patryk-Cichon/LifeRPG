using System;
using System.Collections.Generic;


namespace LifeRPG
{
    public record NagrodaSklepu(int Id, string Nazwa, int Koszt)
    {
        public string Opis => $"{Nazwa} ({Koszt} zł)";
    }

    public record WynikZakupu(bool Sukces, string Komunikat, int BrakujaceZloto = 0);

    public static class Sklep
    {
        public static IReadOnlyList<NagrodaSklepu> DomyslneNagrody { get; } = new List<NagrodaSklepu>
        {
            new(1, "Odcinek serialu / godzina grania bez wyrzutów sumienia", 50),
            new(2, "Kawa na mieście / mały cheat meal", 100),
            new(3, "Nowa książka lub gra", 300)
        };

        public static WynikZakupu KupNagrode(Statystyki staty, NagrodaSklepu nagroda)
        {
            if (staty == null)
                return new WynikZakupu(false, "Brak statystyk gracza.");

            if (staty.Zloto >= nagroda.Koszt)
            {
                staty.Zloto -= nagroda.Koszt;
                return new WynikZakupu(
                    true,
                    $"Kupiłeś: {nagroda.Nazwa} za {nagroda.Koszt} zł. Pozostało: {staty.Zloto} zł."
                );
            }

            int brakuje = nagroda.Koszt - staty.Zloto;
            return new WynikZakupu(
                false,
                $"Za mało złota na „{nagroda.Nazwa}”. Brakuje Ci {brakuje} zł.",
                brakuje
            );
        }
    }
}