using System;

namespace projekt
{
    internal class Sprzet
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public decimal CenaZaDzien { get; set; }
        public bool Dostepny { get; set; }

        public Sprzet(int id, string nazwa, decimal cena)
        {
            Id = id;
            Nazwa = nazwa;
            CenaZaDzien = cena;
            Dostepny = true;
        }
        public virtual void Wyswietl()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Nazwa: " + Nazwa);
            Console.WriteLine("Cena za dzien: " + CenaZaDzien);
            Console.WriteLine("Dostepny: " + Dostepny);
        }
    }
}
