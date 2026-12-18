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
    }
}