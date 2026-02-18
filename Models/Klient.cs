using System;

namespace projekt
{
    internal class Klient
    {
        public int Id { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }

        public Klient(int id, string imie, string nazwisko)
        {
            Id = id;
            Imie = imie;
            Nazwisko = nazwisko;
        }

        public void Wyswietl()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Imie: " + Imie);
            Console.WriteLine("Nazwisko: " + Nazwisko);
        }
    }
}
