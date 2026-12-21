using SoundScenesOpenAL_Library;

namespace SoundScenesOpenAL_GUI
{
    // Teksty pomocy (HelpForm). Linie łączone "\r\n" - wielowierszowy TextBox łamie wiersze tylko na CRLF.
    // Krok i obrót słuchacza wzięte ze stałych ListenerControl, żeby pomoc nie rozjechała się z programem.
    // Przy zmianie skrótów w menu albo w ProcessCmdKey trzeba poprawić też te teksty.
    internal static class HelpTexts
    {
        private static string Lines(params string[] lines) => string.Join("\r\n", lines);

        public static string About => Lines(
            "SoundScenesGUI - kreator binauralnych scen dźwiękowych.",
            "",
            "Źródła dźwięku poruszają się wokół słuchacza, a program odtwarza scenę przestrzennie: " +
            "OpenAL Soft przez bibliotekę OpenTK, z HRTF (słuchanie na słuchawkach).",
            "",
            "Co można zrobić:",
            "- wczytać scenę z pliku JSON albo CSV i zapisać ją do JSON,",
            "- dodawać, edytować i usuwać źródła (plik WAV mono, miejsce startu, odcinki ruchu),",
            "- odtworzyć scenę i w trakcie poruszać słuchaczem z klawiatury,",
            "- wyeksportować scenę do pliku WAV (stereo, 44,1 kHz) do użycia w innych programach.",
            "",
            "Praca dyplomowa: \"Projekt i implementacja kreatora dźwiękowych scen binauralnych " +
            "zrealizowanego z użyciem biblioteki OpenTK\".",
            "",
            "Skróty klawiszowe: menu Pomoc, Skróty klawiszowe albo F1.");

        public static string MainWindow => Lines(
            "Menu otwiera Alt z literą: Alt+P Plik, Alt+E Edycja, Alt+O Odtwarzanie, Alt+U Ustawienia, Alt+C Pomoc. " +
            "W otwartym menu pozycję wybiera podkreślona litera.",
            "",
            "Plik",
            "Ctrl+N - nowa scena",
            "Ctrl+O - wczytaj scenę z pliku JSON",
            "Ctrl+S - zapisz",
            "Ctrl+Shift+S - zapisz jako",
            "Ctrl+Shift+E - eksportuj scenę do pliku WAV; Esc przerywa eksport",
            "",
            "Edycja",
            "Ctrl+L - przejdź do listy źródeł",
            "Ctrl+D - dodaj źródło (start w miejscu słuchacza)",
            "E albo Enter - edytuj źródło zaznaczone na liście",
            "U albo Delete - usuń źródło zaznaczone na liście",
            "Shift+F10 albo klawisz menu - menu kontekstowe listy źródeł",
            "Ctrl+E - włącz albo wyłącz dodawanie źródeł myszą (kliknięcie na planszy dodaje źródło)",
            "",
            "Odtwarzanie",
            "F5 - uruchom scenę",
            "F6 albo spacja - pauza i wznowienie",
            "F7 albo Esc - zatrzymaj",
            "",
            "Ruch słuchacza w trakcie odtwarzania",
            $"W albo strzałka w górę - krok do przodu ({ListenerControl.StepMetres} m)",
            "S albo strzałka w dół - krok do tyłu",
            "A, D - krok w lewo, w prawo",
            $"Strzałka w lewo, w prawo - obrót o {ListenerControl.TurnDegrees} stopni",
            "",
            "Ustawienia",
            "Alt+U, H - HRTF: Włączony, Wyłączony albo Domyślny (decyduje OpenAL Soft). " +
            "Działa od następnego uruchomienia sceny; eksport do WAV ma HRTF zawsze włączony.",
            "",
            "Pomoc",
            "F1 - ta pomoc; w okienku źródła F1 pokazuje pomoc do tego okienka",
            "",
            "Mysz w widoku 3D",
            "Przeciąganie lewym albo środkowym przyciskiem - obrót widoku",
            "Kółko - przybliżenie i oddalenie");

        public static string SourceDialog => Lines(
            "Tu ustawiasz jedno źródło dźwięku: plik, miejsce startu, głośność i ruch. " +
            "Tab przechodzi między polami, Alt z literą przenosi od razu do pola.",
            "",
            "Alt+P - plik WAV (ścieżka); Alt+W - wybierz plik z dysku",
            "Alt+N - nazwa źródła; pusta = nazwa pliku",
            "Alt+X, Alt+Z - miejsce startu w metrach: X dodatnie w prawo, Z dodatnie do tyłu (za słuchaczem), " +
            "Z ujemne przed słuchaczem",
            "Alt+S - czas startu w sekundach od początku sceny",
            "Alt+G - głośność od 0 do 1",
            "Alt+I - zasięg pełnej głośności w metrach: do tej odległości dźwięk ma pełną głośność, " +
            "dalej każde dwukrotne oddalenie to 6 dB ciszej",
            "Alt+T - pętla: dźwięk odtwarzany w kółko",
            "",
            "Ruch",
            "Alt+O - lista odcinków ruchu. Odcinki idą po kolei w czasie: każdy zaczyna się tam, " +
            "gdzie skończył się poprzedni.",
            "Alt+A - dodaj odcinek; kursor przechodzi do pola Kierunek",
            "Alt+U - usuń zaznaczony odcinek",
            "Alt+K - kierunek w stopniach: 0 przód, 90 prawo, 180 tył, 270 lewo",
            "Alt+R - prędkość w metrach na sekundę",
            "Alt+C - czas końca: chwila sceny w sekundach, w której odcinek się kończy (nie długość odcinka)",
            "Postój: prędkość 0 i czas końca; kierunek można zostawić pusty.",
            "Brak odcinków: źródło stoi w miejscu startu do końca sceny.",
            "Liczby można wpisywać z przecinkiem albo kropką.",
            "",
            "Enter - OK (zapisuje źródło w scenie), Esc - Anuluj",
            "F1 - ta pomoc");
    }
}
