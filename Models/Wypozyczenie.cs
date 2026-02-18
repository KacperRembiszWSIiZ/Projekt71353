using System;

namespace projekt
{
    internal class Wypozyczenie
    {
        public int Id { get; set; }
        public int KlientId { get; set; }
        public int SprzetId { get; set; }
        public DateTime DataWypozyczenia { get; set; }
        public DateTime? DataZwrotu { get; set; }

        public Wypozyczenie(int id, int klientId, int sprzetId){
            Id = id;
            KlientId = klientId;
            SprzetId = sprzetId;
            DataWypozyczenia = DateTime.Now;
        }
    }
}
