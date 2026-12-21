namespace SoundScenesOpenAL_GUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            plikToolStripMenuItem1 = new ToolStripMenuItem();
            uruchomSceneToolStripMenuItem = new ToolStripMenuItem();
            zatrzymajSceneToolStripMenuItem = new ToolStripMenuItem();
            odtwarzanieToolStripMenuItem = new ToolStripMenuItem();
            ustawieniaToolStripMenuItem = new ToolStripMenuItem();
            hrtfToolStripMenuItem = new ToolStripMenuItem();
            hrtfWlaczonyToolStripMenuItem = new ToolStripMenuItem();
            hrtfWylaczonyToolStripMenuItem = new ToolStripMenuItem();
            hrtfDomyslnyToolStripMenuItem = new ToolStripMenuItem();
            pomocToolStripMenuItem = new ToolStripMenuItem();
            skrotyKlawiszoweToolStripMenuItem = new ToolStripMenuItem();
            oProgramieToolStripMenuItem = new ToolStripMenuItem();
            pauzaToolStripMenuItem = new ToolStripMenuItem();
            toolStripButtonPause = new ToolStripButton();
            otwórzToolStripMenuItem1 = new ToolStripMenuItem();
            jSONToolStripMenuItem = new ToolStripMenuItem();
            cSVToolStripMenuItem = new ToolStripMenuItem();
            zamknijToolStripMenuItem1 = new ToolStripMenuItem();
            nowaScenaToolStripMenuItem = new ToolStripMenuItem();
            zapiszToolStripMenuItem = new ToolStripMenuItem();
            zapiszJakoToolStripMenuItem = new ToolStripMenuItem();
            eksportujWavToolStripMenuItem = new ToolStripMenuItem();
            edycjaToolStripMenuItem = new ToolStripMenuItem();
            trybEdycjiToolStripMenuItem = new ToolStripMenuItem();
            dodajZrodloToolStripMenuItem = new ToolStripMenuItem();
            edytujZrodloToolStripMenuItem = new ToolStripMenuItem();
            usunZrodloToolStripMenuItem = new ToolStripMenuItem();
            listaZrodelToolStripMenuItem = new ToolStripMenuItem();
            contextMenuSources = new ContextMenuStrip(components);
            edytujZrodloContextMenuItem = new ToolStripMenuItem();
            usunZrodloContextMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            editModeLabel = new ToolStripStatusLabel();
            statusLabel = new ToolStripStatusLabel();
            toolStripSeparatorEdit = new ToolStripSeparator();
            toolStripButtonEdit = new ToolStripButton();
            toolStrip1 = new ToolStrip();
            toolStripButtonStart = new ToolStripButton();
            toolStripButtonStop = new ToolStripButton();
            panelSources = new Panel();
            listSources = new ListBox();
            panelSourceButtons = new Panel();
            buttonEditSource = new Button();
            buttonDeleteSource = new Button();
            labelSources = new Label();
            menuStrip1.SuspendLayout();
            contextMenuSources.SuspendLayout();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            panelSources.SuspendLayout();
            panelSourceButtons.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            // Litery po "&" = skróty mnemoniczne (Alt+litera otwiera menu, w otwartym menu sama litera wybiera
            // pozycję) - dla czytnika ekranu (NVDA) i obsługi bez myszy; na każdym poziomie menu litery są różne
            menuStrip1.Items.AddRange(new ToolStripItem[] { plikToolStripMenuItem1, edycjaToolStripMenuItem, odtwarzanieToolStripMenuItem, ustawieniaToolStripMenuItem, pomocToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // plikToolStripMenuItem1
            // 
            plikToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { nowaScenaToolStripMenuItem, otwórzToolStripMenuItem1, zapiszToolStripMenuItem, zapiszJakoToolStripMenuItem, eksportujWavToolStripMenuItem, zamknijToolStripMenuItem1 });
            plikToolStripMenuItem1.Name = "plikToolStripMenuItem1";
            plikToolStripMenuItem1.Size = new Size(38, 20);
            plikToolStripMenuItem1.Text = "&Plik";
            // 
            // uruchomSceneToolStripMenuItem
            // 
            uruchomSceneToolStripMenuItem.Name = "uruchomSceneToolStripMenuItem";
            uruchomSceneToolStripMenuItem.ShortcutKeys = Keys.F5;
            uruchomSceneToolStripMenuItem.Size = new Size(180, 22);
            uruchomSceneToolStripMenuItem.Text = "&Uruchom";
            uruchomSceneToolStripMenuItem.Click += uruchomSceneToolStripMenuItem_Click;
            //
            // odtwarzanieToolStripMenuItem
            //
            odtwarzanieToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { uruchomSceneToolStripMenuItem, pauzaToolStripMenuItem, zatrzymajSceneToolStripMenuItem });
            odtwarzanieToolStripMenuItem.Name = "odtwarzanieToolStripMenuItem";
            odtwarzanieToolStripMenuItem.Size = new Size(84, 20);
            odtwarzanieToolStripMenuItem.Text = "&Odtwarzanie";
            //
            // ustawieniaToolStripMenuItem
            //
            ustawieniaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hrtfToolStripMenuItem });
            ustawieniaToolStripMenuItem.Name = "ustawieniaToolStripMenuItem";
            ustawieniaToolStripMenuItem.Size = new Size(76, 20);
            ustawieniaToolStripMenuItem.Text = "&Ustawienia";
            //
            // hrtfToolStripMenuItem
            // Trzy tryby jak klawisz "h" w konsoli; obsługa wspólna w MainForm.hrtfMode_Click
            //
            hrtfToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hrtfWlaczonyToolStripMenuItem, hrtfWylaczonyToolStripMenuItem, hrtfDomyslnyToolStripMenuItem });
            hrtfToolStripMenuItem.Name = "hrtfToolStripMenuItem";
            hrtfToolStripMenuItem.Size = new Size(180, 22);
            hrtfToolStripMenuItem.Text = "&HRTF";
            //
            // hrtfWlaczonyToolStripMenuItem
            //
            hrtfWlaczonyToolStripMenuItem.Checked = true;
            hrtfWlaczonyToolStripMenuItem.Name = "hrtfWlaczonyToolStripMenuItem";
            hrtfWlaczonyToolStripMenuItem.Size = new Size(180, 22);
            hrtfWlaczonyToolStripMenuItem.Text = "&Włączony";
            hrtfWlaczonyToolStripMenuItem.Click += hrtfMode_Click;
            //
            // hrtfWylaczonyToolStripMenuItem
            //
            hrtfWylaczonyToolStripMenuItem.Name = "hrtfWylaczonyToolStripMenuItem";
            hrtfWylaczonyToolStripMenuItem.Size = new Size(180, 22);
            hrtfWylaczonyToolStripMenuItem.Text = "W&yłączony";
            hrtfWylaczonyToolStripMenuItem.Click += hrtfMode_Click;
            //
            // hrtfDomyslnyToolStripMenuItem
            //
            hrtfDomyslnyToolStripMenuItem.Name = "hrtfDomyslnyToolStripMenuItem";
            hrtfDomyslnyToolStripMenuItem.Size = new Size(180, 22);
            hrtfDomyslnyToolStripMenuItem.Text = "&Domyślny";
            hrtfDomyslnyToolStripMenuItem.Click += hrtfMode_Click;
            //
            // pomocToolStripMenuItem
            // "Pomo&c" (Alt+C), bo P ma już Plik
            //
            pomocToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { skrotyKlawiszoweToolStripMenuItem, oProgramieToolStripMenuItem });
            pomocToolStripMenuItem.Name = "pomocToolStripMenuItem";
            pomocToolStripMenuItem.Size = new Size(57, 20);
            pomocToolStripMenuItem.Text = "Pomo&c";
            //
            // skrotyKlawiszoweToolStripMenuItem
            // F1 w oknie głównym; w okienku źródła F1 pokazuje pomoc do okienka (AddSourceForm.OnHelpRequested)
            //
            skrotyKlawiszoweToolStripMenuItem.Name = "skrotyKlawiszoweToolStripMenuItem";
            skrotyKlawiszoweToolStripMenuItem.ShortcutKeys = Keys.F1;
            skrotyKlawiszoweToolStripMenuItem.Size = new Size(200, 22);
            skrotyKlawiszoweToolStripMenuItem.Text = "&Skróty klawiszowe";
            skrotyKlawiszoweToolStripMenuItem.Click += skrotyKlawiszoweToolStripMenuItem_Click;
            //
            // oProgramieToolStripMenuItem
            //
            oProgramieToolStripMenuItem.Name = "oProgramieToolStripMenuItem";
            oProgramieToolStripMenuItem.Size = new Size(200, 22);
            oProgramieToolStripMenuItem.Text = "&O programie";
            oProgramieToolStripMenuItem.Click += oProgramieToolStripMenuItem_Click;
            //
            // pauzaToolStripMenuItem
            // Spacja (w trakcie odtwarzania) obsługiwana w ProcessCmdKey - pozycja menu nie może mieć jej jako skrótu
            //
            pauzaToolStripMenuItem.Name = "pauzaToolStripMenuItem";
            pauzaToolStripMenuItem.ShortcutKeys = Keys.F6;
            pauzaToolStripMenuItem.Size = new Size(180, 22);
            pauzaToolStripMenuItem.Text = "&Pauza";
            pauzaToolStripMenuItem.Click += pauzaToolStripMenuItem_Click;
            //
            // zatrzymajSceneToolStripMenuItem
            //
            zatrzymajSceneToolStripMenuItem.Name = "zatrzymajSceneToolStripMenuItem";
            zatrzymajSceneToolStripMenuItem.ShortcutKeys = Keys.F7;
            zatrzymajSceneToolStripMenuItem.Size = new Size(180, 22);
            zatrzymajSceneToolStripMenuItem.Text = "&Zatrzymaj";
            zatrzymajSceneToolStripMenuItem.Click += zatrzymajSceneToolStripMenuItem_Click;
            //
            // otwórzToolStripMenuItem1
            // 
            otwórzToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { jSONToolStripMenuItem, cSVToolStripMenuItem });
            otwórzToolStripMenuItem1.Name = "otwórzToolStripMenuItem1";
            otwórzToolStripMenuItem1.Size = new Size(124, 22);
            otwórzToolStripMenuItem1.Text = "&Wczytaj";
            // 
            // jSONToolStripMenuItem
            // 
            jSONToolStripMenuItem.Name = "jSONToolStripMenuItem";
            jSONToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            jSONToolStripMenuItem.Size = new Size(102, 22);
            jSONToolStripMenuItem.Text = "&JSON";
            jSONToolStripMenuItem.Click += jSONToolStripMenuItem_Click;
            //
            // cSVToolStripMenuItem
            //
            cSVToolStripMenuItem.Name = "cSVToolStripMenuItem";
            cSVToolStripMenuItem.Size = new Size(102, 22);
            cSVToolStripMenuItem.Text = "&CSV";
            cSVToolStripMenuItem.Click += cSVToolStripMenuItem_Click;
            // 
            // zamknijToolStripMenuItem1
            // 
            zamknijToolStripMenuItem1.Name = "zamknijToolStripMenuItem1";
            zamknijToolStripMenuItem1.Size = new Size(124, 22);
            zamknijToolStripMenuItem1.Text = "Za&mknij";
            zamknijToolStripMenuItem1.Click += zamknijToolStripMenuItem1_Click;
            //
            // nowaScenaToolStripMenuItem
            //
            nowaScenaToolStripMenuItem.Name = "nowaScenaToolStripMenuItem";
            nowaScenaToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            nowaScenaToolStripMenuItem.Size = new Size(180, 22);
            nowaScenaToolStripMenuItem.Text = "&Nowa scena";
            nowaScenaToolStripMenuItem.Click += nowaScenaToolStripMenuItem_Click;
            //
            // zapiszToolStripMenuItem
            //
            zapiszToolStripMenuItem.Name = "zapiszToolStripMenuItem";
            zapiszToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            zapiszToolStripMenuItem.Size = new Size(180, 22);
            zapiszToolStripMenuItem.Text = "&Zapisz";
            zapiszToolStripMenuItem.Click += zapiszToolStripMenuItem_Click;
            //
            // zapiszJakoToolStripMenuItem
            //
            zapiszJakoToolStripMenuItem.Name = "zapiszJakoToolStripMenuItem";
            zapiszJakoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            zapiszJakoToolStripMenuItem.Size = new Size(180, 22);
            zapiszJakoToolStripMenuItem.Text = "Zapisz &jako...";
            zapiszJakoToolStripMenuItem.Click += zapiszJakoToolStripMenuItem_Click;
            //
            // eksportujWavToolStripMenuItem
            //
            eksportujWavToolStripMenuItem.Name = "eksportujWavToolStripMenuItem";
            eksportujWavToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.E;
            eksportujWavToolStripMenuItem.Size = new Size(240, 22);
            eksportujWavToolStripMenuItem.Text = "&Eksportuj do WAV...";
            eksportujWavToolStripMenuItem.Click += eksportujWavToolStripMenuItem_Click;
            //
            // edycjaToolStripMenuItem
            //
            edycjaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listaZrodelToolStripMenuItem, dodajZrodloToolStripMenuItem, edytujZrodloToolStripMenuItem, usunZrodloToolStripMenuItem, trybEdycjiToolStripMenuItem });
            edycjaToolStripMenuItem.Name = "edycjaToolStripMenuItem";
            edycjaToolStripMenuItem.Size = new Size(56, 20);
            edycjaToolStripMenuItem.Text = "&Edycja";
            //
            // trybEdycjiToolStripMenuItem
            //
            trybEdycjiToolStripMenuItem.CheckOnClick = true;
            trybEdycjiToolStripMenuItem.Name = "trybEdycjiToolStripMenuItem";
            trybEdycjiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            trybEdycjiToolStripMenuItem.Size = new Size(180, 22);
            trybEdycjiToolStripMenuItem.Text = "Dodawanie źródeł &myszą";
            trybEdycjiToolStripMenuItem.CheckedChanged += editMode_CheckedChanged;
            //
            // dodajZrodloToolStripMenuItem
            //
            dodajZrodloToolStripMenuItem.Name = "dodajZrodloToolStripMenuItem";
            dodajZrodloToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D;
            dodajZrodloToolStripMenuItem.Size = new Size(180, 22);
            dodajZrodloToolStripMenuItem.Text = "&Dodaj źródło...";
            dodajZrodloToolStripMenuItem.Click += dodajZrodloToolStripMenuItem_Click;
            //
            // edytujZrodloToolStripMenuItem
            // Enter/E i Delete/U działają na liście źródeł (listSources_KeyDown), w menu tylko opis klawisza -
            // prawdziwy skrót działałby w całym oknie
            //
            edytujZrodloToolStripMenuItem.Name = "edytujZrodloToolStripMenuItem";
            edytujZrodloToolStripMenuItem.ShortcutKeyDisplayString = "E, Enter";
            edytujZrodloToolStripMenuItem.Size = new Size(180, 22);
            edytujZrodloToolStripMenuItem.Text = "&Edytuj źródło...";
            edytujZrodloToolStripMenuItem.Click += buttonEditSource_Click;
            //
            // usunZrodloToolStripMenuItem
            //
            usunZrodloToolStripMenuItem.Name = "usunZrodloToolStripMenuItem";
            usunZrodloToolStripMenuItem.ShortcutKeyDisplayString = "U, Delete";
            usunZrodloToolStripMenuItem.Size = new Size(180, 22);
            usunZrodloToolStripMenuItem.Text = "&Usuń źródło";
            usunZrodloToolStripMenuItem.Click += buttonDeleteSource_Click;
            //
            // listaZrodelToolStripMenuItem
            //
            listaZrodelToolStripMenuItem.Name = "listaZrodelToolStripMenuItem";
            listaZrodelToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            listaZrodelToolStripMenuItem.Size = new Size(180, 22);
            listaZrodelToolStripMenuItem.Text = "&Lista źródeł";
            listaZrodelToolStripMenuItem.Click += listaZrodelToolStripMenuItem_Click;
            //
            // contextMenuSources
            //
            contextMenuSources.Items.AddRange(new ToolStripItem[] { edytujZrodloContextMenuItem, usunZrodloContextMenuItem });
            contextMenuSources.Name = "contextMenuSources";
            contextMenuSources.Size = new Size(140, 48);
            //
            // edytujZrodloContextMenuItem
            //
            edytujZrodloContextMenuItem.Name = "edytujZrodloContextMenuItem";
            edytujZrodloContextMenuItem.ShortcutKeyDisplayString = "E, Enter";
            edytujZrodloContextMenuItem.Size = new Size(139, 22);
            edytujZrodloContextMenuItem.Text = "&Edytuj...";
            edytujZrodloContextMenuItem.Click += buttonEditSource_Click;
            //
            // usunZrodloContextMenuItem
            //
            usunZrodloContextMenuItem.Name = "usunZrodloContextMenuItem";
            usunZrodloContextMenuItem.ShortcutKeyDisplayString = "U, Delete";
            usunZrodloContextMenuItem.Size = new Size(139, 22);
            usunZrodloContextMenuItem.Text = "&Usuń";
            usunZrodloContextMenuItem.Click += buttonDeleteSource_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { editModeLabel, statusLabel });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            //
            // statusLabel
            //
            statusLabel.Name = "statusLabel";
            //
            // editModeLabel
            //
            editModeLabel.BackColor = Color.Orange;
            editModeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            editModeLabel.ForeColor = Color.Black;
            editModeLabel.Name = "editModeLabel";
            editModeLabel.Text = "DODAWANIE MYSZĄ";
            editModeLabel.Visible = false;
            statusLabel.Size = new Size(0, 17);
            //
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonStart, toolStripButtonPause, toolStripButtonStop, toolStripSeparatorEdit, toolStripButtonEdit });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButtonStart
            // 
            toolStripButtonStart.CheckOnClick = true;
            toolStripButtonStart.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonStart.Image = Properties.Resources.Play;
            toolStripButtonStart.ImageTransparentColor = Color.Magenta;
            toolStripButtonStart.Name = "toolStripButtonStart";
            toolStripButtonStart.Size = new Size(23, 22);
            toolStripButtonStart.Text = "Start";
            toolStripButtonStart.ToolTipText = "Start (F5)";
            toolStripButtonStart.Click += toolStripButtonStart_Click;
            //
            // toolStripButtonPause
            // Obrazek i tekst podmieniane w pauzie na Play / "Wznów" - setPauseView. Tekst nie jest widoczny,
            // ale czytnik ekranu podaje go jako nazwę przycisku
            //
            toolStripButtonPause.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonPause.Image = Properties.Resources.Pause;
            toolStripButtonPause.ImageTransparentColor = Color.Magenta;
            toolStripButtonPause.Size = new Size(23, 22);
            toolStripButtonPause.Name = "toolStripButtonPause";
            toolStripButtonPause.Text = "Pauza";
            toolStripButtonPause.ToolTipText = "Pauza (F6, spacja)";
            toolStripButtonPause.Click += pauzaToolStripMenuItem_Click;
            //
            // toolStripButtonStop
            // 
            toolStripButtonStop.CheckOnClick = true;
            toolStripButtonStop.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonStop.Image = Properties.Resources.Stop;
            toolStripButtonStop.ImageTransparentColor = Color.Magenta;
            toolStripButtonStop.Name = "toolStripButtonStop";
            toolStripButtonStop.Size = new Size(23, 22);
            toolStripButtonStop.Text = "Stop";
            toolStripButtonStop.ToolTipText = "Stop (F7, Esc)";
            toolStripButtonStop.Click += toolStripButtonStop_Click;
            //
            // toolStripSeparatorEdit
            //
            toolStripSeparatorEdit.Name = "toolStripSeparatorEdit";
            //
            // toolStripButtonEdit
            //
            toolStripButtonEdit.CheckOnClick = true;
            toolStripButtonEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit.Name = "toolStripButtonEdit";
            toolStripButtonEdit.Text = "Dodaj myszą";
            toolStripButtonEdit.ToolTipText = "Kliknięcie na planszy dodaje źródło w tym miejscu (Ctrl+E)";
            toolStripButtonEdit.CheckedChanged += editMode_CheckedChanged;
            //
            // panelSources
            //
            panelSources.Controls.Add(listSources);
            panelSources.Controls.Add(panelSourceButtons);
            panelSources.Controls.Add(labelSources);
            panelSources.Dock = DockStyle.Right;
            panelSources.Name = "panelSources";
            panelSources.Padding = new Padding(4);
            panelSources.Size = new Size(200, 379);
            panelSources.TabIndex = 4;
            //
            // labelSources
            //
            labelSources.Dock = DockStyle.Top;
            labelSources.Name = "labelSources";
            labelSources.Size = new Size(192, 20);
            labelSources.Text = "Źródła w scenie:";
            //
            // listSources
            //
            listSources.Dock = DockStyle.Fill;
            listSources.IntegralHeight = false;
            listSources.AccessibleName = "Źródła w scenie";
            listSources.ContextMenuStrip = contextMenuSources;
            listSources.Name = "listSources";
            listSources.TabIndex = 0;
            listSources.SelectedIndexChanged += listSources_SelectedIndexChanged;
            listSources.DoubleClick += buttonEditSource_Click;
            listSources.KeyDown += listSources_KeyDown;
            listSources.MouseDown += listSources_MouseDown;
            //
            // panelSourceButtons
            //
            panelSourceButtons.Controls.Add(buttonEditSource);
            panelSourceButtons.Controls.Add(buttonDeleteSource);
            panelSourceButtons.Dock = DockStyle.Bottom;
            panelSourceButtons.Name = "panelSourceButtons";
            panelSourceButtons.Size = new Size(192, 35);
            //
            // buttonEditSource
            //
            buttonEditSource.Location = new Point(0, 6);
            buttonEditSource.Name = "buttonEditSource";
            buttonEditSource.Size = new Size(94, 27);
            buttonEditSource.TabIndex = 1;
            buttonEditSource.Text = "Edytuj...";
            buttonEditSource.UseVisualStyleBackColor = true;
            buttonEditSource.Click += buttonEditSource_Click;
            //
            // buttonDeleteSource
            //
            buttonDeleteSource.Location = new Point(98, 6);
            buttonDeleteSource.Name = "buttonDeleteSource";
            buttonDeleteSource.Size = new Size(94, 27);
            buttonDeleteSource.TabIndex = 2;
            buttonDeleteSource.Text = "Usuń";
            buttonDeleteSource.UseVisualStyleBackColor = true;
            buttonDeleteSource.Click += buttonDeleteSource_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            // Panel dodany jako pierwszy = dokowany po paskach, więc zajmuje prawą stronę między paskiem narzędzi a paskiem stanu
            Controls.Add(panelSources);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "SoundScenesGUI";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuSources.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panelSourceButtons.ResumeLayout(false);
            panelSources.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem plikToolStripMenuItem1;
        private ToolStripMenuItem uruchomSceneToolStripMenuItem;
        private ToolStripMenuItem zatrzymajSceneToolStripMenuItem;
        private ToolStripMenuItem odtwarzanieToolStripMenuItem;
        private ToolStripMenuItem ustawieniaToolStripMenuItem;
        private ToolStripMenuItem hrtfToolStripMenuItem;
        private ToolStripMenuItem hrtfWlaczonyToolStripMenuItem;
        private ToolStripMenuItem hrtfWylaczonyToolStripMenuItem;
        private ToolStripMenuItem hrtfDomyslnyToolStripMenuItem;
        private ToolStripMenuItem pomocToolStripMenuItem;
        private ToolStripMenuItem skrotyKlawiszoweToolStripMenuItem;
        private ToolStripMenuItem oProgramieToolStripMenuItem;
        private ToolStripMenuItem pauzaToolStripMenuItem;
        private ToolStripButton toolStripButtonPause;
        private ToolStripMenuItem otwórzToolStripMenuItem1;
        private ToolStripMenuItem jSONToolStripMenuItem;
        private ToolStripMenuItem cSVToolStripMenuItem;
        private ToolStripMenuItem zamknijToolStripMenuItem1;
        private ToolStripMenuItem nowaScenaToolStripMenuItem;
        private ToolStripMenuItem zapiszToolStripMenuItem;
        private ToolStripMenuItem zapiszJakoToolStripMenuItem;
        private ToolStripMenuItem eksportujWavToolStripMenuItem;
        private ToolStripMenuItem edycjaToolStripMenuItem;
        private ToolStripMenuItem trybEdycjiToolStripMenuItem;
        private ToolStripMenuItem dodajZrodloToolStripMenuItem;
        private ToolStripMenuItem edytujZrodloToolStripMenuItem;
        private ToolStripMenuItem usunZrodloToolStripMenuItem;
        private ToolStripMenuItem listaZrodelToolStripMenuItem;
        private ContextMenuStrip contextMenuSources;
        private ToolStripMenuItem edytujZrodloContextMenuItem;
        private ToolStripMenuItem usunZrodloContextMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel editModeLabel;
        private ToolStripSeparator toolStripSeparatorEdit;
        private ToolStripButton toolStripButtonEdit;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButtonStart;
        private ToolStripButton toolStripButtonStop;
        private Panel panelSources;
        private Label labelSources;
        private ListBox listSources;
        private Panel panelSourceButtons;
        private Button buttonEditSource;
        private Button buttonDeleteSource;
    }
}
