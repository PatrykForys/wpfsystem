
namespace SzkolaWPF
{
    public class Uczen
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Klasa { get; set; }
        public int Numer { get; set; }

        public Uczen(
            string imie,
            string nazwisko,
            string klasa,
            int numer)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Klasa = klasa;
            Numer = numer;
        }

        public override string ToString()
        {
            return $"{Imie} {Nazwisko} klasa: {Klasa} nr: {Numer}";
        }
    }
}
