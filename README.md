# \# System zarządzania uczniami szkoły

# 

# \## Opis projektu

# 

# System zarządzania uczniami szkoły to aplikacja desktopowa napisana w języku \*\*C#\*\* z wykorzystaniem technologii \*\*WPF (Windows Presentation Foundation)\*\*.

# 

# Aplikacja służy do wczytywania danych uczniów z pliku tekstowego, grupowania ich według klas, sortowania oraz wyświetlania w czytelnym interfejsie graficznym.

# 

# Program umożliwia również zapisywanie wyników sortowania do pliku tekstowego.

# 

# Interfejs aplikacji posiada ciemny motyw kolorystyczny z czarnym tłem, zaokrąglonymi przyciskami oraz dynamicznymi zakładkami dla poszczególnych klas.

# 

# \## Funkcjonalności

# 

# \- Wczytywanie danych uczniów z pliku `uczniowie.txt`.

# \- Automatyczne grupowanie uczniów według klas.

# \- Automatyczne tworzenie zakładek na podstawie nazw klas.

# \- Wyświetlanie wszystkich uczniów w jednej zakładce.

# \- Wyświetlanie uczniów z wybranej klasy.

# \- Sortowanie uczniów według numeru w dzienniku.

# \- Sortowanie uczniów alfabetycznie według nazwiska.

# \- Automatyczne sortowanie nazw klas alfabetycznie.

# \- Wyświetlanie aktualnej liczby uczniów.

# \- Zapisywanie wyników obu sposobów sortowania do pliku `wynik.txt`.

# \- Wczytywanie danych z wybranego pliku tekstowego.

# \- Zapisywanie wyników w wybranej lokalizacji.

# 

# \## Wygląd aplikacji

# 

# Aplikacja posiada ciemny motyw graficzny.

# 

# Zastosowane kolory:

# 

# \- Tło główne: `#000000`.

# \- Tło paneli: `#111111`.

# \- Nagłówki tabeli: `#222222`.

# \- Naprzemienne wiersze tabeli: `#1A1A1A`.

# \- Tekst: `#FFFFFF`.

# \- Przyciski sortowania: `#222222`.

# \- Przycisk wczytywania: `#2563EB`.

# \- Przycisk zapisywania: `#16A34A`.

# 

# Przyciski oraz zakładki posiadają zaokrąglone rogi.

# 

# \## Zakładki klas

# 

# Program automatycznie tworzy zakładki na podstawie klas znalezionych w pliku wejściowym.

# 

# Pierwsza zakładka o nazwie \*\*Wszyscy\*\* wyświetla wszystkich uczniów.

# 

# Pozostałe zakładki odpowiadają poszczególnym klasom.

# 

# Przykładowo, jeśli w pliku znajdują się klasy:

# 

# \- 3c

# \- 4blo

# \- 5a

# \- 1b

# 

# Program automatycznie utworzy zakładki:

# 

# \- Wszyscy

# \- Klasa 1b

# \- Klasa 3c

# \- Klasa 4blo

# \- Klasa 5a

# 

# Nie trzeba ręcznie dodawać nowych zakładek w kodzie. Wystarczy dopisać uczniów do pliku tekstowego i ponownie go wczytać.

# 

# \## Struktura programu

# 

# Program składa się z pięciu głównych plików.

# 

# \### 1\\. MainWindow.xaml

# 

# Plik odpowiada za wygląd interfejsu graficznego aplikacji.

# 

# Zawiera:

# 

# \- Główne okno programu.

# \- Nagłówek aplikacji.

# \- Przyciski obsługujące funkcje programu.

# \- Dynamiczne zakładki klas.

# \- Tabele wyświetlające dane uczniów.

# \- Informację o liczbie uczniów.

# 

# Zawiera również style odpowiedzialne za ciemny motyw, kolory oraz zaokrąglenia elementów interfejsu.

# 

# \### 2\\. MainWindow.xaml.cs

# 

# Plik odpowiada za logikę działania interfejsu.

# 

# Najważniejsze funkcje:

# 

# \- `Wczytaj\_Click()` – umożliwia wybranie i wczytanie pliku z danymi uczniów.

# \- `SortujNumer\_Click()` – sortuje uczniów według numeru w dzienniku.

# \- `SortujNazwisko\_Click()` – sortuje uczniów według nazwiska.

# \- `Zapisz\_Click()` – zapisuje wyniki sortowania do pliku.

# \- `OdswiezTabele()` – odświeża zakładki i dane uczniów.

# \- `DodajZakladke()` – tworzy zakładkę dla określonej klasy.

# \- `TabKlasy\_SelectionChanged()` – obsługuje zmianę wybranej zakładki.

# \- `AktualizujLiczbe()` – aktualizuje liczbę wyświetlanych uczniów.

# 

# \### 3\\. Uczen.cs

# 

# Klasa przechowująca informacje o pojedynczym uczniu.

# 

# Zawiera właściwości:

# 

# \- `Imie` – imię ucznia.

# \- `Nazwisko` – nazwisko ucznia.

# \- `Klasa` – oznaczenie klasy.

# \- `Numer` – numer ucznia w dzienniku.

# 

# Zawiera również konstruktor inicjalizujący dane ucznia.

# 

# \### 4\\. Grupa.cs

# 

# Klasa odpowiedzialna za przechowywanie uczniów należących do jednej klasy.

# 

# Zawiera:

# 

# \- `Nazwa` – nazwę klasy.

# \- `Uczniowie` – listę uczniów należących do danej klasy.

# 

# Najważniejsze metody:

# 

# \- `Dodaj()` – dodaje ucznia do grupy.

# \- `SortujPoNumerze()` – sortuje uczniów według numeru.

# \- `SortujPoNazwisku()` – sortuje uczniów alfabetycznie według nazwiska.

# 

# \### 5\\. Szkola.cs

# 

# Główna klasa zarządzająca wszystkimi uczniami i klasami.

# 

# Przechowuje listę grup w postaci `List<Grupa>`.

# 

# Najważniejsze metody:

# 

# \- `Wczytaj()` – wczytuje uczniów z pliku tekstowego i przypisuje ich do odpowiednich klas.

# \- `SortujGrupy()` – sortuje klasy alfabetycznie.

# \- `SortujPoNumerze()` – sortuje uczniów według numerów w dzienniku.

# \- `SortujPoNazwisku()` – sortuje uczniów według nazwisk.

# \- `PobierzWszystkich()` – zwraca listę wszystkich uczniów.

# \- `Zapisz()` – zapisuje oba zestawy posortowanych danych do pliku.

# 

# \## Format pliku wejściowego

# 

# Dane uczniów powinny znajdować się w pliku `uczniowie.txt`.

# 

# Każdy uczeń musi być zapisany w osobnym wierszu według następującego schematu:

# 

# text

# 

# ```text

# Imię Nazwisko Klasa Numer

# ```

# 

# Przykładowa zawartość pliku:

# 

# text

# 

# ```text

# Marcel Strug 4blo 12

# Wiktor Bloch 4blo 5

# Nikolas Bis 3c 8

# Oliwia Guder 4blo 2

# Franciszek Gorzelanny 3c 15

# Jakub Kowalski 4blo 7

# Adam Nowak 3c 3

# Kacper Wojciechowski 4blo 18

# Maja Lewandowska 3c 11

# Zuzanna Kaminska 4blo 9

# ```

# 

# Każdy wiersz powinien zawierać dokładnie cztery pola:

# 

# 1\. Imię.

# 2\. Nazwisko.

# 3\. Nazwę klasy.

# 4\. Numer ucznia.

# 

# \## Sortowanie danych

# 

# Program oferuje dwa sposoby sortowania.

# 

# \### Sortowanie po numerze

# 

# Uczniowie w każdej klasie są sortowani rosnąco według numeru w dzienniku.

# 

# Przykład:

# 

# text

# 

# ```text

# Julia Kozlowska 3c 1

# Adam Nowak 3c 3

# Filip Wozniak 3c 6

# ```

# 

# \### Sortowanie po nazwisku

# 

# Uczniowie w każdej klasie są sortowani alfabetycznie według nazwiska.

# 

# Przykład:

# 

# text

# 

# ```text

# Nikolas Bis 3c 8

# Franciszek Gorzelanny 3c 15

# Maja Lewandowska 3c 11

# ```

# 

# Sortowanie odbywa się osobno w każdej klasie.

# 

# \## Plik wynikowy

# 

# Po wybraniu przycisku \*\*Zapisz wyniki\*\* użytkownik może wskazać lokalizację pliku wynikowego.

# 

# Program zapisuje dwa zestawy danych:

# 

# 1\. SORTOWANIE PO NUMERZE.

# 2\. SORTOWANIE PO NAZWISKU.

# 

# Przykładowa zawartość pliku:

# 

# text

# 

# ```text

# SORTOWANIE PO NUMERZE

# 

# Klasa: 3c

# Julia Kozlowska 3c 1

# Adam Nowak 3c 3

# Filip Wozniak 3c 6

# 

# Klasa: 4blo

# Oliwia Guder 4blo 2

# Wiktoria Krupa 4blo 3

# 

# SORTOWANIE PO NAZWISKU

# 

# Klasa: 3c

# Nikolas Bis 3c 8

# Franciszek Gorzelanny 3c 15

# Maja Lewandowska 3c 11

# ```

# 

# \## Uruchomienie programu

# 

# 1\. Otwórz projekt w programie Visual Studio.

# 2\. Upewnij się, że wszystkie pliki `.cs` oraz `.xaml` znajdują się w projekcie.

# 3\. Dodaj plik `uczniowie.txt` do projektu.

# 4\. Kliknij plik `uczniowie.txt` i ustaw:

# &#x20;  - Build Action: `Content`.

# &#x20;  - Copy to Output Directory: `Copy if newer`.

# 5\. Ustaw projekt WPF jako projekt startowy.

# 6\. Uruchom aplikację klawiszem `F5`.

# 

# Aplikacja automatycznie spróbuje wczytać plik `uczniowie.txt` podczas uruchamiania.

# 

# \## Wykorzystane technologie

# 

# \- \*\*Język programowania:\*\* C#

# \- \*\*Technologia interfejsu:\*\* WPF

# \- \*\*Środowisko programistyczne:\*\* Visual Studio

# \- \*\*Biblioteki:\*\* .NET oraz standardowe biblioteki C#

# \- \*\*Kontenery danych:\*\* `List<T>`

# \- \*\*Sortowanie:\*\* LINQ (`OrderBy`, `SelectMany`)

# \- \*\*Obsługa plików:\*\* `System.IO`

# \- \*\*Interfejs graficzny:\*\* XAML

# 

# \## Cel projektu

# 

# Celem projektu jest praktyczne wykorzystanie programowania obiektowego w języku C#, tworzenia klas i obiektów, przechowywania danych w listach oraz sortowania danych.

# 

# Projekt pokazuje również zastosowanie technologii WPF do tworzenia aplikacji desktopowych, obsługi zdarzeń, dynamicznego generowania elementów interfejsu oraz operacji odczytu i zapisu plików tekstowych.

# 

