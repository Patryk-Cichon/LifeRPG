using System;
using System.IO;

namespace LifeRPG
{
    public class DziennikAktywnosci
    {
        public void ZapiszAktywnosc(string aktywnosc, int czas)
        {
            string wpis = $"{DateTime.Now}: {aktywnosc} - Czas trwania: {czas} minut";
            try
            {
                File.AppendAllText("dziennik.txt",  wpis + Environment.NewLine);
                Console.WriteLine("\n[System] Aktywność została zapisana w dzienniku.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Błąd zapisu dziennika]: {ex.Message}");
            }
        }
        public void WyswietlDziennik()
        {
            try
            {
                if (File.Exists("dziennik.txt"))
                {
                    string[] wpisy = File.ReadAllLines("dziennik.txt");
                    Console.WriteLine("\nDziennik aktywności:");
                    foreach (string wpis in wpisy)
                    {
                        Console.WriteLine(wpis);
                    }
                }
                else
                {
                    Console.WriteLine("\n[System] Nie znaleziono dziennika aktywności.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Błąd odczytu dziennika]: {ex.Message}");
            }
        }
    }
}
 