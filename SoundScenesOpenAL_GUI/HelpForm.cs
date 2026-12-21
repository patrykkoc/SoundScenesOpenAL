namespace SoundScenesOpenAL_GUI
{
    // Okienko pomocy (menu Pomoc i F1): tekst w wielowierszowym polu tylko do odczytu - NVDA czyta je strzałkami
    // linia po linii (MessageBox czytałby tylko całość naraz) - i przycisk Zamknij (Esc i Enter też zamykają).
    // Bez Designera: dwie kontrolki ustawiane w konstruktorze. Teksty w HelpTexts.
    public class HelpForm : Form
    {
        private readonly TextBox _text;

        public HelpForm(string title, string text)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(600, 450);

            _text = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Text = text,
                AccessibleName = title,
                TabIndex = 0
            };
            var buttonClose = new Button
            {
                Text = "&Zamknij",
                DialogResult = DialogResult.Cancel,
                Dock = DockStyle.Bottom,
                Height = 30,
                TabIndex = 1
            };

            // Kolejność ma znaczenie przy dokowaniu: przycisk dodany później dokuje się pierwszy (na dole),
            // pole tekstu wypełnia resztę
            Controls.Add(_text);
            Controls.Add(buttonClose);
            AcceptButton = buttonClose;
            CancelButton = buttonClose;

            // Kursor na początku tekstu, bez zaznaczenia (TextBox po wejściu fokusem zaznacza cały tekst)
            Shown += (_, _) =>
            {
                _text.Focus();
                _text.Select(0, 0);
            };
        }
    }
}
