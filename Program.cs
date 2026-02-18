using System;

namespace projekt
{
    class Program
    {
        static void Main(string[] args)
        {
            WypozyczalniaService service = new WypozyczalniaService();
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine("WYPOZYCZALNIA SPRZETU");
                Console.WriteLine("1. Dodaj sprzet");
                Console.WriteLine("2. Wyswietl sprzet");
                Console.WriteLine("3. Edytuj sprzet");
                Console.WriteLine("4. Usun sprzet");
                Console.WriteLine("5. Dodaj klienta");
                Console.WriteLine("6. Wyswietl klientow");
                Console.WriteLine("7. Edytuj klienta");
                Console.WriteLine("8. Usun klienta");
                Console.WriteLine("9. Wypozycz sprzet");
                Console.WriteLine("10. Zwroc sprzet");
                Console.WriteLine("11. Wyswietl wypozyczenia");
                Console.WriteLine("0. Wyjscie");

                int wybor;
                while (!int.TryParse(Console.ReadLine(), out wybor))
                {
                    Console.WriteLine("Podaj poprawny numer opcji:");
                }

                Console.Clear();

                if (wybor == 1) service.DodajSprzet();
                else if (wybor == 2) service.WyswietlSprzet();
                else if (wybor == 3) service.EdytujSprzet();
                else if (wybor == 4) service.UsunSprzet();
                else if (wybor == 5) service.DodajKlienta();
                else if (wybor == 6) service.WyswietlKlientow();
                else if (wybor == 7) service.EdytujKlienta();
                else if (wybor == 8) service.UsunKlienta();
                else if (wybor == 9) service.Wypozycz();
                else if (wybor == 10) service.Zwroc();
                else if (wybor == 11) service.WyswietlWypozyczenia();
                else if (wybor == 0) dziala = false;

                if (dziala)
                {
                    Console.WriteLine("Nacisnij klawisz aby wrocic do menu");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}
