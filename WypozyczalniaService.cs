using System;
using System.Collections.Generic;

namespace projekt
{
    internal class WypozyczalniaService
    {
        private List<Sprzet> sprzety;
        private List<Klient> klienci;
        private List<Wypozyczenie> wypozyczenia;

        private int nextSprzetId = 1;
        private int nextKlientId = 1;
        private int nextWypozyczenieId = 1;

        // konstruktor - wczytuje dane z plikow
        public WypozyczalniaService()
        {
            klienci = FileManager.WczytajKlientow();
            sprzety = FileManager.WczytajSprzet();
            wypozyczenia = FileManager.WczytajWypozyczenia();

            // ustalanie kolejnego id klienta
            if (klienci.Count > 0)
            {
                int maxId = 0;

                foreach (Klient k in klienci)
                {
                    if (k.Id > maxId)
                    {
                        maxId = k.Id;
                    }
                }

                nextKlientId = maxId + 1;
            }

            // ustalanie kolejnego id sprzetu
            if (sprzety.Count > 0)
            {
                int maxId = 0;

                foreach (Sprzet s in sprzety)
                {
                    if (s.Id > maxId)
                    {
                        maxId = s.Id;
                    }
                }

                nextSprzetId = maxId + 1;
            }

            // ustalanie kolejnego id wypozyczenia
            if (wypozyczenia.Count > 0)
            {
                int maxId = 0;

                foreach (Wypozyczenie w in wypozyczenia)
                {
                    if (w.Id > maxId)
                    {
                        maxId = w.Id;
                    }
                }

                nextWypozyczenieId = maxId + 1;
            }
        }

        public void DodajSprzet()
        {
            Console.WriteLine("Podaj nazwe sprzetu:");
            string nazwa = Console.ReadLine() ?? "";

            Console.WriteLine("Podaj cene za dzien:");

            decimal cena;
            while (!decimal.TryParse(Console.ReadLine(), out cena))
            {
                Console.WriteLine("Podaj poprawna wartosc:");
            }

            Console.WriteLine("Typ sprzetu:");
            Console.WriteLine("1 - Zimowy");
            Console.WriteLine("2 - Letni");
            Console.WriteLine("3 - Wodny");
            Console.WriteLine("4 - Halowy");

            int wybor;
            while (!int.TryParse(Console.ReadLine(), out wybor))
            {
                Console.WriteLine("Podaj liczbe:");
            }

            Sprzet nowy;

            if (wybor == 1)
            {
                nowy = new SprzetZimowy(nextSprzetId, nazwa, cena);
            }
            else if (wybor == 2)
            {
                nowy = new SprzetLetni(nextSprzetId, nazwa, cena);
            }
            else if (wybor == 3)
            {
                nowy = new SprzetWodny(nextSprzetId, nazwa, cena);
            }
            else
            {
                nowy = new SprzetHalowy(nextSprzetId, nazwa, cena);
            }

            sprzety.Add(nowy);
            nextSprzetId++;

            FileManager.ZapiszSprzet(sprzety);

            Console.WriteLine("Sprzet dodany");
        }

        public void WyswietlSprzet()
        {
            foreach (Sprzet s in sprzety)
            {
                s.Wyswietl();
                Console.WriteLine("----------------");
            }
        }
        public void DodajKlienta()
        {
            Console.WriteLine("Podaj imie:");
            string imie = Console.ReadLine() ?? "";

            Console.WriteLine("Podaj nazwisko:");
            string nazwisko = Console.ReadLine() ?? "";

            Klient k = new Klient(nextKlientId, imie, nazwisko);
            klienci.Add(k);
            nextKlientId++;

            FileManager.ZapiszKlientow(klienci);

            Console.WriteLine("Klient dodany");
        }

        public void WyswietlKlientow()
        {
            foreach (Klient k in klienci)
            {
                k.Wyswietl();
                Console.WriteLine("----------------");
            }
        }

        public void UsunKlienta()
        {
            Console.WriteLine("Podaj id klienta do usuniecia:");

            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Klient? znaleziony = null;

            foreach (Klient k in klienci)
            {
                if (k.Id == id)
                {
                    znaleziony = k;
                }
            }

            if (znaleziony == null)
            {
                Console.WriteLine("Nie znaleziono klienta");
                return;
            }

            klienci.Remove(znaleziony);
            FileManager.ZapiszKlientow(klienci);

            Console.WriteLine("Klient usuniety");
        }

        public void EdytujKlienta()
        {
            Console.WriteLine("Podaj id klienta do edycji:");

            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Klient? znaleziony = null;

            foreach (Klient k in klienci)
            {
                if (k.Id == id)
                {
                    znaleziony = k;
                }
            }

            if (znaleziony == null)
            {
                Console.WriteLine("Nie znaleziono klienta");
                return;
            }

            Console.WriteLine("Nowe imie:");
            string noweImie = Console.ReadLine() ?? "";
            znaleziony.Imie = noweImie;

            Console.WriteLine("Nowe nazwisko:");
            string noweNazwisko = Console.ReadLine() ?? "";
            znaleziony.Nazwisko = noweNazwisko;

            FileManager.ZapiszKlientow(klienci);

            Console.WriteLine("Dane zaktualizowane");
        }

        public void Wypozycz()
        {
            Console.WriteLine("Podaj id klienta:");

            int klientId;
            while (!int.TryParse(Console.ReadLine(), out klientId))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Console.WriteLine("Podaj id sprzetu:");

            int sprzetId;
            while (!int.TryParse(Console.ReadLine(), out sprzetId))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Sprzet? wybranySprzet = null;

            foreach (Sprzet s in sprzety)
            {
                if (s.Id == sprzetId && s.Dostepny == true)
                {
                    wybranySprzet = s;
                }
            }

            if (wybranySprzet == null)
            {
                Console.WriteLine("Sprzet niedostepny");
                return;
            }

            Wypozyczenie w = new Wypozyczenie(nextWypozyczenieId, klientId, sprzetId);
            wypozyczenia.Add(w);

            wybranySprzet.Dostepny = false;
            nextWypozyczenieId++;

            FileManager.ZapiszWypozyczenia(wypozyczenia);
            FileManager.ZapiszSprzet(sprzety);

            Console.WriteLine("Wypozyczenie wykonane");
        }

        public void Zwroc()
        {
            Console.WriteLine("Podaj id wypozyczenia:");

            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Wypozyczenie? znalezione = null;

            foreach (Wypozyczenie w in wypozyczenia)
            {
                if (w.Id == id)
                {
                    znalezione = w;
                }
            }

            if (znalezione == null)
            {
                Console.WriteLine("Nie znaleziono wypozyczenia");
                return;
            }

            znalezione.DataZwrotu = DateTime.Now;

            foreach (Sprzet s in sprzety)
            {
                if (s.Id == znalezione.SprzetId)
                {
                    s.Dostepny = true;
                }
            }

            FileManager.ZapiszWypozyczenia(wypozyczenia);
            FileManager.ZapiszSprzet(sprzety);

            Console.WriteLine("Sprzet zwrocony");
        }

        public void WyswietlWypozyczenia()
        {
            foreach (Wypozyczenie w in wypozyczenia)
            {
                Console.WriteLine("ID: " + w.Id);
                Console.WriteLine("Klient ID: " + w.KlientId);
                Console.WriteLine("Sprzet ID: " + w.SprzetId);
                Console.WriteLine("Data wypozyczenia: " + w.DataWypozyczenia);
                Console.WriteLine("Data zwrotu: " + w.DataZwrotu);
                Console.WriteLine("----------------");
            }
        }
        public void EdytujSprzet()
        {
            Console.WriteLine("Podaj id sprzetu do edycji:");

            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Sprzet? znaleziony = null;

            foreach (Sprzet s in sprzety)
            {
                if (s.Id == id)
                {
                    znaleziony = s;
                }
            }

            if (znaleziony == null)
            {
                Console.WriteLine("Nie znaleziono sprzetu");
                return;
            }

            Console.WriteLine("Nowa nazwa:");
            string nowaNazwa = Console.ReadLine() ?? "";
            znaleziony.Nazwa = nowaNazwa;

            Console.WriteLine("Nowa cena za dzien:");

            decimal nowaCena;
            while (!decimal.TryParse(Console.ReadLine(), out nowaCena))
            {
                Console.WriteLine("Podaj poprawna wartosc:");
            }

            znaleziony.CenaZaDzien = nowaCena;

            FileManager.ZapiszSprzet(sprzety);

            Console.WriteLine("Sprzet zaktualizowany");
        }

        public void UsunSprzet()
        {
            Console.WriteLine("Podaj id sprzetu do usuniecia:");

            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Podaj poprawne id:");
            }

            Sprzet? znaleziony = null;

            foreach (Sprzet s in sprzety)
            {
                if (s.Id == id)
                {
                    znaleziony = s;
                }
            }

            if (znaleziony == null)
            {
                Console.WriteLine("Nie znaleziono sprzetu");
                return;
            }

            sprzety.Remove(znaleziony);

            FileManager.ZapiszSprzet(sprzety);

            Console.WriteLine("Sprzet usuniety");
        }


    }
}
