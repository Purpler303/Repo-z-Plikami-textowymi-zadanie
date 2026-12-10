using System;
using System.IO;
using System.Text.Json;
namespace pracownik
{
    class program
    {
        static void Main()
        {
            Console.WriteLine("Pracownicy:");
            Console.WriteLine("=================");
            var prac1 = new prac("Ania", 20, "Informatyk");
            var prac2 = new prac("Franek", 68, "Kierownik");
            List<prac> pracownicy = [prac1,prac2];
            foreach (var p in pracownicy)
            {
                Console.WriteLine($"Imię: {p.Imie}, Wiek: {p.Wiek}, Stanowisko: {p.Stanowisko}");
            }
            string plik = "./Pracownicy.json";
            string json = JsonSerializer.Serialize(plik);
            if (File.Exists(plik))
            {
                string zawartosc = File.ReadAllText(plik);

            }
        }
    }
}


