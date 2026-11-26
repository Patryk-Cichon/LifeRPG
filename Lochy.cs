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

        }
    }
}