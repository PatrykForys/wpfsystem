
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SzkolaWPF
{
    public class Szkola
    {
        public List<Grupa> Klasy { get; set; }

        public Szkola()
        {
            Klasy = new List<Grupa>();
        }

        // Wczytywanie uczniow z pliku
        public void Wczytaj(string nazwaPliku)
        {
            Klasy.Clear();

            string[] linie = File.ReadAllLines(nazwaPliku);

            foreach (string linia in linie)
            {
                string[] dane = linia.Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                if (dane.Length != 4)
                    continue;

                if (!int.TryParse(dane[3], out int numer))
                    continue;

                Uczen u = new Uczen(
                    dane[0],
                    dane[1],
                    dane[2],
                    numer
                );

                Grupa grupa = Klasy.FirstOrDefault(
                    g => g.Nazwa == u.Klasa
                );

                if (grupa == null)
                {
                    grupa = new Grupa(u.Klasa);
                    Klasy.Add(grupa);
                }

                grupa.Dodaj(u);
            }

            SortujGrupy();
        }

        // Sortowanie klas
        public void SortujGrupy()
        {
            Klasy = Klasy
                .OrderBy(g => g.Nazwa)
                .ToList();
        }

        // Sortowanie po numerze
        public void SortujPoNumerze()
        {
            SortujGrupy();

            foreach (Grupa grupa in Klasy)
            {
                grupa.SortujPoNumerze();
            }
        }

        // Sortowanie po nazwisku
        public void SortujPoNazwisku()
        {
            SortujGrupy();

            foreach (Grupa grupa in Klasy)
            {
                grupa.SortujPoNazwisku();
            }
        }

        // Pobieranie wszystkich uczniow
        public List<Uczen> PobierzWszystkich()
        {
            return Klasy
                .OrderBy(g => g.Nazwa)
                .SelectMany(g => g.Uczniowie)
                .ToList();
        }

        // Zapisywanie wynikow
        public void Zapisz(string nazwaPliku)
        {
            using (StreamWriter plik = new StreamWriter(nazwaPliku))
            {
                // Sortowanie po numerze
                plik.WriteLine("SORTOWANIE PO NUMERZE");
                plik.WriteLine();

                SortujPoNumerze();

                foreach (Grupa grupa in Klasy)
                {
                    plik.WriteLine("Klasa: " + grupa.Nazwa);

                    foreach (Uczen u in grupa.Uczniowie)
                    {
                        plik.WriteLine(
                            $"{u.Imie} {u.Nazwisko} {u.Klasa} {u.Numer}"
                        );
                    }

                    plik.WriteLine();
                }

                // Sortowanie po nazwisku
                plik.WriteLine("SORTOWANIE PO NAZWISKU");
                plik.WriteLine();

                SortujPoNazwisku();

                foreach (Grupa grupa in Klasy)
                {
                    plik.WriteLine("Klasa: " + grupa.Nazwa);

                    foreach (Uczen u in grupa.Uczniowie)
                    {
                        plik.WriteLine(
                            $"{u.Imie} {u.Nazwisko} {u.Klasa} {u.Numer}"
                        );
                    }

                    plik.WriteLine();
                }
            }
        }
    }
}
