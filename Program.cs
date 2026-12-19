using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.IO;



namespace LifeRPG
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj imie swojego bohatera: ");
            string name = Console.ReadLine();
            Console.WriteLine($"\nWitaj w świecie LifeRPG, {name}!\n");

            Statystyki statyGracza = MenedzerZapisu.Wczytaj();
            List<Aktywnosc> aktywnosci = new List<Aktywnosc>
            {
                new Aktywnosc('1', "Trening siłowy", "Sprawność"),
                new Aktywnosc('2', "Nauka języka", "Inteligencja"),
                new Aktywnosc('3', "Programowanie C#", "Wiedza"),
                new Aktywnosc('4', "Porządki / Dyscyplina", "Dyscyplina"),
                new Aktywnosc('5', "Bieganie", "Sprawność")
            };


            bool dziala = true;

            while (dziala)
            {
                // Wyświetlamy aktualne statystyki przed każdym wyborem
                Console.WriteLine("\n==============================");
                statyGracza.WyswietlStatystyki();
                Console.WriteLine("==============================\n");

                Console.WriteLine("Wybierz zadanie do wykonania:");
                Console.WriteLine("Wybierz zadanie do wykonania:");
                foreach (Aktywnosc a in aktywnosci)
                {
                    Console.WriteLine($"{a.Klawisz}. {a.Nazwa} ({a.NazwaStatystyki})");
                }
                Console.WriteLine("L - Wejdź do Lochu");
                Console.WriteLine("S -Sprawdzenie statystyk - Wciśnij");
                Console.WriteLine("Z - Zapisz grę");
                Console.WriteLine("D - Wyświetl dziennik aktywności");
                Console.WriteLine("Inny klawisz - Wyjście z gry");
                Console.WriteLine("U - usuń postać i zapis");
                Console.WriteLine("B - Sklep");
                Console.Write("\nTwój wybór: ");
                int czas=0;
                char x = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Przejście do nowej linii po wciśnięciu klawisza
                DziennikAktywnosci dziennik = new DziennikAktywnosci();

                Aktywnosc? wybranaAktywnosc = aktywnosci.Find(a => a.Klawisz == x);

                if (wybranaAktywnosc != null)
                {
                bool poprawnyCzas = false;
                while (!poprawnyCzas)
                {
                Console.WriteLine("Jak długo wykonywałeś zadanie? (w minutach):");
                string? czasWykonania = Console.ReadLine();

                if (int.TryParse(czasWykonania, out czas) && czas >= 0)
                {
                poprawnyCzas = true;
                }
                else
                {
                Console.WriteLine("Wpisz poprawną liczbę minut (np. 30).");
                }
                }

                    int przyrost = statyGracza.DodajPunktyZaAktywnosc(wybranaAktywnosc.NazwaStatystyki, czas);
                    Console.WriteLine($"[+] {wybranaAktywnosc.NazwaStatystyki} wzrosła o {przyrost} punktów!");
                    dziennik.ZapiszAktywnosc(wybranaAktywnosc.Nazwa, czas);
                }
                
                else if (x == 'S' || x == 's')
                {
                    statyGracza.WyswietlStatystyki();
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                }
                else if (x == 'Z' || x == 'z')
                {
                    MenedzerZapisu.Zapisz(statyGracza);
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                }
                else if (x == 'u' || x == 'U')
                {
                    Console.WriteLine("\nCzy na pewno chcesz usunąć postać? (T/N)");
                    char usuniecie = Console.ReadKey().KeyChar;
                    Console.WriteLine();

                    if (usuniecie == 'T' || usuniecie == 't')
                    {
                        if (File.Exists("zapis.json"))
                        {
                        File.Delete("zapis.json");
                        }

                        statyGracza = new Statystyki();
                        MenedzerZapisu.Zapisz(statyGracza);

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Usunięto postać i zresetowano statystyki.");
                        Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine("Anulowano usuwanie.");
                        }
                    }
               
            
                else if (x == 'l' || x == 'L')
                {
                   //Lochy.Wejdz(statyGracza);
                   MenedzerZapisu.Zapisz(statyGracza);

                }
                else if (x == 'd' || x == 'D')
                {
                    
                    dziennik.WyswietlDziennik();
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                }
                else if (x == 'b' || x == 'B')
                {
                    //Sklep.OtworzSklep(statyGracza);
                    MenedzerZapisu.Zapisz(statyGracza);
                }
                else
                {
                    Console.WriteLine("\nDziękujemy za grę! Do zobaczenia!");
                    dziala = false;
                    break;
                
                }

            statyGracza.Poziom = ((statyGracza.Sprawność + statyGracza.Dyscyplina+ statyGracza.Inteligencja + statyGracza.Wiedza)/100)+1;

                


                Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
                Console.ReadKey();
                Console.Clear(); 
            }
        }
    }
}
    
