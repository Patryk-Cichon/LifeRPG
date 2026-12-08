using System;
using System.IO;
using System.Text.Json;


namespace LifeRPG
{
    public class MenedzerZapisu
    {
        private static string SciezkaJson = "zapis.json";

        private static JsonSerializerOptions opcjeJson = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static void Zapisz(Statystyki staty)
        {
        string json = JsonSerializer.Serialize(staty, opcjeJson);
        File.WriteAllText(SciezkaJson, json);
        }
    
   public static Statystyki Wczytaj()
        {
            if (!File.Exists(SciezkaJson))
            {
            return new Statystyki();
            }
        string json = File.ReadAllText(SciezkaJson);
         return JsonSerializer.Deserialize<Statystyki>(json, opcjeJson) ?? new Statystyki();
        }
    }
}

