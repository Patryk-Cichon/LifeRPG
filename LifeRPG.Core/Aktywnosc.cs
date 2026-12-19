namespace LifeRPG
{
    public class Aktywnosc
    {
        public char Klawisz { get; set; }
        public string Nazwa { get; set; }
        public string NazwaStatystyki { get; set; }

        public Aktywnosc(char klawisz, string nazwa, string nazwaStatystyki)
        {
            Klawisz = klawisz;
            Nazwa = nazwa;
            NazwaStatystyki = nazwaStatystyki;
        }
        public static IReadOnlyList<Aktywnosc> Domyslne { get; } = new List<Aktywnosc>
        {
            new('1', "Trening siłowy", "Sprawność"),
            new('2', "Nauka języka", "Inteligencja"),
            new('3', "Programowanie C#", "Wiedza"),
            new('4', "Porządki / Dyscyplina", "Dyscyplina"),
            new('5', "Bieganie", "Sprawność")
        };
    }
}