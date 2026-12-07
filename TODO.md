# Projekt: SzkolaWPF

Aplikacja desktopowa WPF służąca do zarządzania listą uczniów. Program umożliwia wczytywanie danych z pliku tekstowego, wyświetlanie uczniów w tabelach z podziałem na klasy, sortowanie oraz zapisywanie wyników do pliku.

## 1\. Funkcjonalności do wykonania

- [x]Utworzenie aplikacji WPF.
- [x]Przygotowanie głównego okna aplikacji.
- [x]Stworzenie ciemnego interfejsu graficznego.
- [x]Dodanie przycisku wczytywania pliku tekstowego.
- [x]Dodanie obsługi pliku `uczniowie.txt`.
- [x]Automatyczne wczytywanie danych przy uruchomieniu programu.
- [x]Sprawdzanie, czy plik istnieje.
- [x]Obsługa błędów podczas wczytywania danych.
- [x]Wyświetlanie danych uczniów w kontrolce DataGrid.
- [x]Dynamiczne generowanie zakładek dla poszczególnych klas.
- [x]Dodanie zakładki wyświetlającej wszystkich uczniów.
- [x]Filtrowanie uczniów według wybranej klasy.
- [x]Sortowanie uczniów po numerze.
- [x]Sortowanie uczniów po nazwisku.
- [x]Dodanie możliwości zapisywania wyników do pliku tekstowego.
- [x]Obsługa błędów podczas zapisywania danych.
- [x]Odświeżanie tabel po wykonaniu operacji.
- [x]Przywracanie wcześniej wybranej zakładki po odświeżeniu tabel.
- [x]Dodanie komunikatów informujących o powodzeniu operacji.

## 2\. Interfejs graficzny

- [x]Ciemne tło aplikacji.
- [x]Stylizowane przyciski z zaokrąglonymi rogami.
- [x]Efekty najechania kursorem na przyciski.
- [x]Efekt kliknięcia przycisków.
- [x]Ciemny wygląd tabel.
- [x]Naprzemienne kolory wierszy tabeli.
- [x]Stylizowane nagłówki kolumn.
- [x]Podświetlanie zaznaczonego wiersza.
- [x]Dynamiczne zakładki z nazwami klas.
- [x]Podświetlanie aktywnej zakładki.
- [x]Responsywne rozmieszczenie przycisków za pomocą WrapPanel.

## 3\. Dodatkowe funkcjonalności do rozważenia

- [ ]Wyświetlanie aktualnej liczby wszystkich uczniów.
- [ ]Wyświetlanie liczby uczniów w wybranej klasie.
- [ ]Dodawanie nowych uczniów.
- [ ]Usuwanie wybranego ucznia.
- [ ]Edytowanie danych ucznia.
- [ ]Wyszukiwanie uczniów po imieniu i nazwisku.
- [ ]Filtrowanie uczniów według numeru.
- [ ]Dodanie sortowania rosnącego i malejącego.
- [ ]Dodanie komunikatu przed usunięciem ucznia.
- [ ]Dodanie walidacji danych uczniów.
- [ ]Zapamiętywanie ostatnio otwartego pliku.
- [ ]Dodanie informacji o liczbie uczniów w nagłówkach zakładek.

## 4\. Obsługa plików

- [x]Wczytywanie danych z pliku `.txt`.
- [x]Wybór pliku za pomocą OpenFileDialog.
- [x]Zapisywanie wyników za pomocą SaveFileDialog.
- [x]Domyślna nazwa pliku wynikowego `wynik.txt`.
- [x]Obsługa wyjątków podczas operacji plikowych.
- [ ]Dodanie walidacji formatu danych w pliku.
- [ ]Obsługa pustego pliku.
- [ ]Dodanie możliwości eksportowania danych do CSV.

## 5\. Testowanie

- [ ]Sprawdzenie poprawności wczytywania danych.
- [ ]Sprawdzenie działania sortowania po numerze.
- [ ]Sprawdzenie działania sortowania po nazwisku.
- [ ]Sprawdzenie poprawności filtrowania klas.
- [ ]Sprawdzenie zapisywania wyników.
- [ ]Sprawdzenie zachowania programu przy braku pliku.
- [ ]Sprawdzenie obsługi błędnego formatu danych.
- [ ]Sprawdzenie działania aplikacji przy dużej liczbie uczniów.
- [ ]Sprawdzenie poprawności wyświetlania danych po odświeżeniu tabel.

## 6\. Podsumowanie

Podstawowe funkcjonalności aplikacji zostały zaimplementowane. Program umożliwia wczytywanie, wyświetlanie, sortowanie i zapisywanie danych uczniów. Dane są automatycznie dzielone na zakładki odpowiadające poszczególnym klasom.

Interfejs został przygotowany w ciemnej kolorystyce z wykorzystaniem stylizowanych przycisków, tabel i zakładek.

Pozostałe zadania dotyczą przede wszystkim rozbudowy funkcjonalności, poprawy walidacji danych oraz dodatkowego testowania aplikacji.

Uwaga: Zadania oznaczone `[x]` wynikają z przesłanego kodu. Nie widzę jednak implementacji klas `Szkola` i `Uczen`, dlatego nie oznaczałem jako wykonanych funkcjonalności, których nie da się potwierdzić.
