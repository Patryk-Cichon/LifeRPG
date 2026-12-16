using System;

namespace LifeRPG
{
    public class Nagroda
    {
        public string Nazwa { get; set; }
        public int Wartosc { get; set; }

        public Nagroda(string nazwa, int wartosc)
        {
            Nazwa = nazwa;
            Wartosc = wartosc;
        }
    }

}