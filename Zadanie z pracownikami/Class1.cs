using System;
using System.Collections.Generic;
namespace pracownik
{
    internal class prac
    {
        public string Imie {  get; set; }
        public int Wiek { get; set; }
        public string Stanowisko { get; set; }
        public prac(string imie, int wiek, string stanowisko)
        {
            Imie = imie;
            Wiek = wiek;
            Stanowisko = stanowisko;
        }
    }
   
}

