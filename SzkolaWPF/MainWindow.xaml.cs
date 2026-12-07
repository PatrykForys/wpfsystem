
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace SzkolaWPF
{
    public partial class MainWindow : Window
    {
        Szkola szkola = new Szkola();

        public MainWindow()
        {
            InitializeComponent();

            string plik = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "uczniowie.txt"
            );

            if (File.Exists(plik))
            {
                try
                {
                    szkola.Wczytaj(plik);
                    OdswiezTabele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Blad wczytywania pliku: " + ex.Message
                    );
                }
            }
            else
            {
                OdswiezTabele();

                MessageBox.Show(
                    "Nie znaleziono pliku uczniowie.txt"
                );
            }
        }

        // Wczytywanie pliku
        private void Wczytaj_Click(
            object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Pliki tekstowe (*.txt)|*.txt";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    szkola.Wczytaj(dialog.FileName);

                    OdswiezTabele();

                    MessageBox.Show(
                        "Dane zostaly wczytane poprawnie!"
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Blad wczytywania: " + ex.Message
                    );
                }
            }
        }

        // Sortowanie po numerze
        private void SortujNumer_Click(
            object sender, RoutedEventArgs e)
        {
            szkola.SortujPoNumerze();

            OdswiezTabele();
        }

        // Sortowanie po nazwisku
        private void SortujNazwisko_Click(
            object sender, RoutedEventArgs e)
        {
            szkola.SortujPoNazwisku();

            OdswiezTabele();
        }

        // Zapisywanie wynikow
        private void Zapisz_Click(
            object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Pliki tekstowe (*.txt)|*.txt";
            dialog.FileName = "wynik.txt";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    szkola.Zapisz(dialog.FileName);

                    OdswiezTabele();

                    MessageBox.Show(
                        "Wyniki zostaly zapisane!"
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Blad zapisywania: " + ex.Message
                    );
                }
            }
        }

        // Odswiezanie tabel i zakladek
        private void OdswiezTabele()
        {
            string poprzedniaKlasa = "Wszystkie";

            if (TabKlasy.SelectedItem is TabItem staraZakladka)
            {
                poprzedniaKlasa = staraZakladka.Tag.ToString();
            }

            TabKlasy.Items.Clear();

            // Zakladka wszyscy
            DodajZakladke("Wszyscy", "Wszystkie");

            // Automatyczne pobieranie nazw klas
            var nazwyKlas = szkola.Klasy
                .Select(g => g.Nazwa)
                .Distinct()
                .OrderBy(n => n)
                .ToList();

            foreach (string nazwa in nazwyKlas)
            {
                DodajZakladke("Klasa " + nazwa, nazwa);
            }

            // Przywracanie wybranej zakladki
            TabItem wybrana = TabKlasy.Items
                .Cast<TabItem>()
                .FirstOrDefault(t =>
                    t.Tag.ToString() == poprzedniaKlasa
                );

            TabKlasy.SelectedItem = wybrana ?? TabKlasy.Items[0];

        }

        // Tworzenie pojedynczej zakladki
        private void DodajZakladke(
            string naglowek,
            string klasa)
        {
            TabItem tab = new TabItem();

            tab.Header = naglowek;
            tab.Tag = klasa;

            // Tworzenie tabeli
            DataGrid tabela = new DataGrid();

            tabela.AutoGenerateColumns = false;
            tabela.IsReadOnly = true;
            tabela.CanUserAddRows = false;
            tabela.HeadersVisibility =
                DataGridHeadersVisibility.Column;

            // Kolumna numer
            tabela.Columns.Add(new DataGridTextColumn
            {
                Header = "Numer",
                Binding = new Binding("Numer"),
                Width = 100
            });

            // Kolumna imie
            tabela.Columns.Add(new DataGridTextColumn
            {
                Header = "Imię",
                Binding = new Binding("Imie"),
                Width = new DataGridLength(
                    1,
                    DataGridLengthUnitType.Star
                )
            });

            // Kolumna nazwisko
            tabela.Columns.Add(new DataGridTextColumn
            {
                Header = "Nazwisko",
                Binding = new Binding("Nazwisko"),
                Width = new DataGridLength(
                    1,
                    DataGridLengthUnitType.Star
                )
            });

            // Kolumna klasa
            tabela.Columns.Add(new DataGridTextColumn
            {
                Header = "Klasa",
                Binding = new Binding("Klasa"),
                Width = 130
            });

            // Pobieranie uczniow
            var uczniowie = szkola.PobierzWszystkich();

            if (klasa != "Wszystkie")
            {
                uczniowie = uczniowie
                    .Where(u => u.Klasa == klasa)
                    .ToList();
            }

            tabela.ItemsSource = uczniowie;

            // Panel tabeli
            Border panel = new Border
            {
                Background = new SolidColorBrush(
                    Color.FromRgb(17, 17, 17)
                ),

                CornerRadius = new CornerRadius(
                    0, 10, 10, 10
                ),

                Padding = new Thickness(15),
                Child = tabela
            };

            tab.Content = panel;

            TabKlasy.Items.Add(tab);
        }

        // Zmiana zakladki
        private void TabKlasy_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (e.Source == TabKlasy)
            {
            }
        }

        // Aktualizacja liczby uczniow

    }
}
