using System;
using System.Collections.Generic;
using System.IO;

namespace projekt
{
    internal class FileManager
    {
        // sciezka do folderu z danymi
        private static string folder = Path.Combine(Directory.GetCurrentDirectory(), "Dane");

        public static string klienciPlik = Path.Combine(folder, "klienci.txt");
        public static string sprzetPlik = Path.Combine(folder, "sprzet.txt");
        public static string wypozyczeniaPlik = Path.Combine(folder, "wypozyczenia.txt");

        // konstruktor statyczny - tworzy folder jesli nie istnieje
        static FileManager()
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        // zapis klientow do pliku
        public static void ZapiszKlientow(List<Klient> klienci)
        {
            using (StreamWriter sw = new StreamWriter(klienciPlik))
            {
                foreach (Klient k in klienci)
                {
                    sw.WriteLine(k.Id + ";" + k.Imie + ";" + k.Nazwisko);
                }
            }
        }

        // wczytywanie klientow z pliku
        public static List<Klient> WczytajKlientow()
        {
            List<Klient> lista = new List<Klient>();

            if (!File.Exists(klienciPlik))
            {
                return lista;
            }

            string[] linie = File.ReadAllLines(klienciPlik);

            foreach (string linia in linie)
            {
                string[] dane = linia.Split(';');

                int id = int.Parse(dane[0]);
                string imie = dane[1];
                string nazwisko = dane[2];

                Klient k = new Klient(id, imie, nazwisko);
                lista.Add(k);
            }

            return lista;
        }

        // zapis sprzetu do pliku
        public static void ZapiszSprzet(List<Sprzet> sprzety)
        {
            using (StreamWriter sw = new StreamWriter(sprzetPlik))
            {
                foreach (Sprzet s in sprzety)
                {
                    sw.WriteLine(s.Id + ";" + s.Nazwa + ";" + s.CenaZaDzien + ";" + s.Dostepny + ";" + s.GetType().Name);
                }
            }
        }

        // wczytywanie sprzetu z pliku
        public static List<Sprzet> WczytajSprzet()
        {
            List<Sprzet> lista = new List<Sprzet>();

            if (!File.Exists(sprzetPlik))
            {
                return lista;
            }

            string[] linie = File.ReadAllLines(sprzetPlik);

            foreach (string linia in linie)
            {
                // robimy split zeby pobrazc kolejno id, nazwe itp
                string[] dane = linia.Split(';');

                int id = int.Parse(dane[0]);
                string nazwa = dane[1];
                decimal cena = decimal.Parse(dane[2]);
                bool dostepny = bool.Parse(dane[3]);
                string typ = dane[4];

                Sprzet s;

                // sprawdzamy jaki to typ sprzetu
                if (typ == "SprzetZimowy")
                {
                    s = new SprzetZimowy(id, nazwa, cena);
                }
                else if (typ == "SprzetLetni")
                {
                    s = new SprzetLetni(id, nazwa, cena);
                }
                else if (typ == "SprzetWodny")
                {
                    s = new SprzetWodny(id, nazwa, cena);
                }
                else
                {
                    s = new SprzetHalowy(id, nazwa, cena);
                }

                s.Dostepny = dostepny;

                lista.Add(s);
            }

            return lista;
        }

        // zapis wypozyczen do pliku
        public static void ZapiszWypozyczenia(List<Wypozyczenie> wypozyczenia)
        {
            using (StreamWriter sw = new StreamWriter(wypozyczeniaPlik))
            {
                foreach (Wypozyczenie w in wypozyczenia)
                {
                    sw.WriteLine(w.Id + ";" + w.KlientId + ";" + w.SprzetId + ";" + w.DataWypozyczenia + ";" + w.DataZwrotu);
                }
            }
        }

        // wczytywanie wypozyczen z pliku
        public static List<Wypozyczenie> WczytajWypozyczenia()
        {
            List<Wypozyczenie> lista = new List<Wypozyczenie>();

            if (!File.Exists(wypozyczeniaPlik))
            {
                return lista;
            }

            string[] linie = File.ReadAllLines(wypozyczeniaPlik);

            foreach (string linia in linie)
            {
                string[] dane = linia.Split(';');

                int id = int.Parse(dane[0]);
                int klientId = int.Parse(dane[1]);
                int sprzetId = int.Parse(dane[2]);
                DateTime dataW = DateTime.Parse(dane[3]);

                Wypozyczenie w = new Wypozyczenie(id, klientId, sprzetId);
                w.DataWypozyczenia = dataW;

                if (dane.Length > 4)
                {
                    if (!string.IsNullOrEmpty(dane[4]))
                    {
                        w.DataZwrotu = DateTime.Parse(dane[4]);
                    }
                }
                lista.Add(w);
            }
            return lista;
        }
    }
}
