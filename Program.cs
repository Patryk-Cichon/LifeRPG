using System;
using System.Collections.Generic;
using System.Security.Cryptography;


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


            bool dziala = true;

            while (dziala)
            {
                // Wyświetlamy aktualne statystyki przed każdym wyborem
                Console.WriteLine("\n==============================");
                statyGracza.WyswietlStatystyki();
                Console.WriteLine("==============================\n");

                Console.WriteLine("Wybierz zadanie do wykonania:");
                Console.WriteLine("1. Trening siłowy (Sprawność)");
                Console.WriteLine("2. Nauka języka (Inteligencja)");
                Console.WriteLine("3. Programowanie C# (Wiedza)");
                Console.WriteLine("4. Porządki / Dyscyplina (Dyscyplina)");
                Console.WriteLine("5. Wejdź do Lochu");
                Console.WriteLine("S -Sprawdzenie statystyk - Wciśnij");
                Console.WriteLine("Z - Zapisz grę");
                Console.WriteLine("D - Wyświetl dziennik aktywności");
                Console.WriteLine("Inny klawisz - Wyjście z gry");
                Console.WriteLine("U - usuń postać i zapis");
                Console.Write("\nTwój wybór: ");
                int czas=0;
                char x = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Przejście do nowej linii po wciśnięciu klawisza
                DziennikAktywnosci dziennik = new DziennikAktywnosci();

                // Jeśli gracz wcisnął coś spoza zakresu 1-4, kończymy pętlę
                if (x != '1' && x != '2' && x != '3' && x != '4' && x != 'S' && x != 's'&& x!='z'&& x!='Z'&& x != 'u' && x != 'U' && x!= '5' && x!='B' && x!='b' && x!='D' && x!='d')
                {
                    Console.WriteLine("\nKoniec sesji. Do zobaczenia!");
                    dziala = false;
                    break;
                }
                if (x == '1' || x == '2' || x == '3' || x == '4')
                {
            
                bool poprawnyCzas= false;
                    while (!poprawnyCzas)
                    {
                        Console.WriteLine("Jak długo wykonywałeś zadanie? (w minutach):");
                        string czasWykonania = Console.ReadLine();

                        if (int.TryParse(czasWykonania, out czas) && czas >= 0)
                        {
                            poprawnyCzas = true;
                         }
                        else
                        {
                        Console.WriteLine("Wpisz poprawną liczbę minut (np. 30).");
                        }
                    }
                }

                

                if (x == '1')
                {
                    int przyrost = czas / 10;
                    statyGracza.Sprawność += przyrost;
                    Console.WriteLine($"[+] Sprawność wzrosła o {przyrost} punktów!");
                    dziennik.ZapiszAktywnosc("Trening siłowy", czas);

                }
                else if (x == '2')
                {
                    int przyrost = czas / 10;
                    statyGracza.Inteligencja += przyrost;
                    Console.WriteLine($"[+] Inteligencja wzrosła o {przyrost} punktów!");
                    dziennik.ZapiszAktywnosc("Nauka Języków", czas);
                }
                else if (x == '3')
                {
                    int przyrost = czas / 10;
                    statyGracza.Wiedza += przyrost;
                    Console.WriteLine($"[+] Wiedza wzrosła o {przyrost} punktów!");
                    dziennik.ZapiszAktywnosc("Programowanie", czas);
                }
                else if (x == '4')
                {
                    int przyrost = czas / 10;
                    statyGracza.Dyscyplina += przyrost;
                    Console.WriteLine($"[+] Dyscyplina wzrosła o {przyrost} punktów!");
                    dziennik.ZapiszAktywnosc("Porządki", czas);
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
                        if (File.Exists("save.txt"))
                        {
                        File.Delete("save.txt");
                        }

                        statyGracza = new Statystyki();
                        Console.WriteLine("Usunięto postać i zresetowano statystyki.");
                        }
                        else
                        {
                            Console.WriteLine("Anulowano usuwanie.");
                        }
                    }
               
            
                else if (x == '5')
                {
                   Lochy.Wejdz(statyGracza);
                   MenedzerZapisu.Zapisz(statyGracza);

                }
                else if (x == 'd' || x == 'D')
                {
                    
                    dziennik.WyswietlDziennik();
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                }
            

            statyGracza.Poziom = ((statyGracza.Sprawność + statyGracza.Dyscyplina+ statyGracza.Inteligencja + statyGracza.Wiedza)/100)+1;

                


                Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
                Console.ReadKey();
                Console.Clear(); 
            }
        }
    }
}
    
