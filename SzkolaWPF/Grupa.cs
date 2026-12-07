
using System.Collections.Generic;
using System.Linq;

namespace SzkolaWPF
{
    public class Grupa
    {
        public string Nazwa { get; set; }

        public List<Uczen> Uczniowie { get; set; }

        public Grupa(string nazwa)
        {
            Nazwa = nazwa;
            Uczniowie = new List<Uczen>();
        }

        // Dodawanie ucznia
        public void Dodaj(Uczen uczen)
        {
            Uczniowie.Add(uczen);
        }

        // Sortowanie po numerze
        public void SortujPoNumerze()
        {
            Uczniowie = Uczniowie
                .OrderBy(u => u.Numer)
                .ToList();
        }

        // Sortowanie po nazwisku
        public void SortujPoNazwisku()
        {
            Uczniowie = Uczniowie
                .OrderBy(u => u.Nazwisko)
                .ToList();
        }
    }
}
