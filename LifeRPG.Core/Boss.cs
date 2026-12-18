using System;

namespace LifeRPG
{
    public class Boss
    {
        public string Nazwa { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Atak { get; set; }
        public int Pancerz { get; set; }

        // Konstruktor – pozwala wygodnie stworzyć bossa jedną linijką
        public Boss(string nazwa, int maxHp, int atak, int pancerz = 0)
        {
            Nazwa = nazwa;
            MaxHP = maxHp;
            HP = maxHp;
            Atak = atak;
            Pancerz = pancerz;
        }
    }
}