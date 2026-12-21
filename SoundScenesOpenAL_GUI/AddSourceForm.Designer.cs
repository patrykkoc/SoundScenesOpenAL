namespace SoundScenesOpenAL_GUI
{
    partial class AddSourceForm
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
            toolTip = new ToolTip(components);
            labelFile = new Label();
            textBoxFile = new TextBox();
            buttonBrowse = new Button();
            labelName = new Label();
            textBoxName = new TextBox();
            labelX = new Label();
            numericX = new NumericUpDown();
            labelZ = new Label();
            numericZ = new NumericUpDown();
            labelStartTime = new Label();
            numericStartTime = new NumericUpDown();
            labelGain = new Label();
            numericGain = new NumericUpDown();
            labelReferenceDistance = new Label();
            numericReferenceDistance = new NumericUpDown();
            checkBoxLoop = new CheckBox();
            labelSegments = new Label();
            listSegments = new ListBox();
            labelDirection = new Label();
            textBoxDirection = new TextBox();
            labelSpeed = new Label();
            textBoxSpeed = new TextBox();
            labelEndTime = new Label();
            textBoxEndTime = new TextBox();
            buttonAddSegment = new Button();
            buttonRemoveSegment = new Button();
            buttonOk = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZ).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericStartTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericGain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericReferenceDistance).BeginInit();
            SuspendLayout();
            //
            // labelFile
            //
            labelFile.AutoSize = true;
            labelFile.Location = new Point(12, 15);
            labelFile.Name = "labelFile";
            labelFile.Text = "&Plik WAV:";
            //
            // textBoxFile
            //
            textBoxFile.Location = new Point(172, 12);
            textBoxFile.Name = "textBoxFile";
            textBoxFile.Size = new Size(188, 23);
            textBoxFile.TabIndex = 0;
            //
            // buttonBrowse
            //
            buttonBrowse.Location = new Point(366, 11);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(82, 25);
            buttonBrowse.TabIndex = 1;
            buttonBrowse.Text = "&Wybierz...";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            //
            // labelName
            //
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 45);
            labelName.Name = "labelName";
            labelName.Text = "&Nazwa:";
            //
            // textBoxName
            //
            textBoxName.Location = new Point(172, 42);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(276, 23);
            textBoxName.TabIndex = 2;
            //
            // labelX
            //
            labelX.AutoSize = true;
            labelX.Location = new Point(12, 75);
            labelX.Name = "labelX";
            labelX.Text = "Start &X [m]:";
            //
            // numericX
            //
            numericX.DecimalPlaces = 2;
            numericX.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericX.Location = new Point(172, 72);
            numericX.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericX.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericX.Name = "numericX";
            numericX.Size = new Size(100, 23);
            numericX.TabIndex = 3;
            //
            // labelZ
            //
            labelZ.AutoSize = true;
            labelZ.Location = new Point(12, 105);
            labelZ.Name = "labelZ";
            labelZ.Text = "Start &Z [m]:";
            //
            // numericZ
            //
            numericZ.DecimalPlaces = 2;
            numericZ.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericZ.Location = new Point(172, 102);
            numericZ.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericZ.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericZ.Name = "numericZ";
            numericZ.Size = new Size(100, 23);
            numericZ.TabIndex = 4;
            //
            // labelStartTime
            //
            labelStartTime.AutoSize = true;
            labelStartTime.Location = new Point(12, 135);
            labelStartTime.Name = "labelStartTime";
            labelStartTime.Text = "Czas &startu [s]:";
            //
            // numericStartTime
            //
            numericStartTime.DecimalPlaces = 2;
            numericStartTime.Location = new Point(172, 132);
            numericStartTime.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            numericStartTime.Name = "numericStartTime";
            numericStartTime.Size = new Size(100, 23);
            numericStartTime.TabIndex = 5;
            //
            // labelGain
            //
            labelGain.AutoSize = true;
            labelGain.Location = new Point(12, 165);
            labelGain.Name = "labelGain";
            labelGain.Text = "&Głośność (0..1):";
            //
            // numericGain
            //
            numericGain.DecimalPlaces = 2;
            numericGain.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericGain.Location = new Point(172, 162);
            numericGain.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericGain.Name = "numericGain";
            numericGain.Size = new Size(100, 23);
            numericGain.TabIndex = 6;
            numericGain.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // labelReferenceDistance
            //
            labelReferenceDistance.AutoSize = true;
            labelReferenceDistance.Location = new Point(12, 195);
            labelReferenceDistance.Name = "labelReferenceDistance";
            // Nazwa opisowa zamiast fachowej "Odległość odniesienia" (AL_REFERENCE_DISTANCE)
            labelReferenceDistance.Text = "Zas&ięg pełnej głośności [m]:";
            //
            // numericReferenceDistance
            // Opis (AccessibleDescription) NVDA czyta po nazwie pola; ten sam tekst w dymku dla myszy
            //
            numericReferenceDistance.AccessibleDescription = "Do tej odległości od słuchacza dźwięk ma pełną głośność, dalej cichnie (dwa razy dalej = 6 dB ciszej). Większa wartość = dźwięk słychać dalej. 0 = bez tłumienia z odległością.";
            numericReferenceDistance.DecimalPlaces = 2;
            numericReferenceDistance.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            numericReferenceDistance.Location = new Point(172, 192);
            numericReferenceDistance.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericReferenceDistance.Name = "numericReferenceDistance";
            numericReferenceDistance.Size = new Size(100, 23);
            numericReferenceDistance.TabIndex = 7;
            toolTip.SetToolTip(numericReferenceDistance, numericReferenceDistance.AccessibleDescription);
            numericReferenceDistance.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // checkBoxLoop
            //
            checkBoxLoop.AutoSize = true;
            checkBoxLoop.Location = new Point(172, 222);
            checkBoxLoop.Name = "checkBoxLoop";
            checkBoxLoop.TabIndex = 8;
            checkBoxLoop.Text = "Pę&tla (odtwarzaj dźwięk w kółko)";
            checkBoxLoop.UseVisualStyleBackColor = true;
            //
            // labelSegments
            //
            labelSegments.Location = new Point(12, 250);
            labelSegments.Name = "labelSegments";
            labelSegments.Size = new Size(436, 45);
            labelSegments.Text = "&Odcinki ruchu. Postój: prędkość 0 i czas końca (kierunek można zostawić pusty). Brak odcinków = źródło stoi do końca sceny, ale scena z samych takich źródeł trwa 0 s.";
            //
            // listSegments
            // Lista + trzy zwykłe pola zamiast tabeli DataGridView: NVDA czytało komórki tabeli z nagłówkiem, numerem wiersza
            // liczonym od 0 i własnym numerem linii (razem z wierszem nagłówków). Krótka nazwa zamiast całej etykiety nad listą.
            //
            listSegments.AccessibleName = "Odcinki ruchu";
            listSegments.FormattingEnabled = true;
            listSegments.IntegralHeight = false;
            listSegments.Location = new Point(12, 298);
            listSegments.Name = "listSegments";
            listSegments.Size = new Size(436, 79);
            listSegments.TabIndex = 9;
            //
            // labelDirection
            //
            labelDirection.AutoSize = true;
            labelDirection.Location = new Point(12, 388);
            labelDirection.Name = "labelDirection";
            labelDirection.TabIndex = 10;
            labelDirection.Text = "&Kierunek [°]:";
            //
            // textBoxDirection
            // Nazwy pól (z numerem odcinka) ustawia AddSourceForm.showSelectedSegment
            //
            textBoxDirection.Location = new Point(172, 385);
            textBoxDirection.Name = "textBoxDirection";
            textBoxDirection.Size = new Size(100, 23);
            textBoxDirection.TabIndex = 11;
            //
            // labelSpeed
            //
            labelSpeed.AutoSize = true;
            labelSpeed.Location = new Point(12, 418);
            labelSpeed.Name = "labelSpeed";
            labelSpeed.TabIndex = 12;
            labelSpeed.Text = "P&rędkość [m/s]:";
            //
            // textBoxSpeed
            //
            textBoxSpeed.Location = new Point(172, 415);
            textBoxSpeed.Name = "textBoxSpeed";
            textBoxSpeed.Size = new Size(100, 23);
            textBoxSpeed.TabIndex = 13;
            //
            // labelEndTime
            //
            labelEndTime.AutoSize = true;
            labelEndTime.Location = new Point(12, 448);
            labelEndTime.Name = "labelEndTime";
            labelEndTime.TabIndex = 14;
            labelEndTime.Text = "&Czas końca [s]:";
            //
            // textBoxEndTime
            //
            textBoxEndTime.Location = new Point(172, 445);
            textBoxEndTime.Name = "textBoxEndTime";
            textBoxEndTime.Size = new Size(100, 23);
            textBoxEndTime.TabIndex = 15;
            //
            // buttonAddSegment
            //
            // Opis NVDA czyta po nazwie przycisku (tekst etykiety nad listą, której czytnik nie czyta przy liście)
            buttonAddSegment.AccessibleDescription = "Dodaje odcinek ruchu na końcu listy i przechodzi do pola Kierunek. Kierunek w stopniach, prędkość w metrach na sekundę, czas końca = chwila sceny w sekundach, w której odcinek się kończy. Postój: prędkość 0 i czas końca, kierunek można zostawić pusty. Brak odcinków = źródło stoi do końca sceny, ale scena z samych takich źródeł trwa 0 s.";
            buttonAddSegment.Location = new Point(338, 384);
            buttonAddSegment.Name = "buttonAddSegment";
            buttonAddSegment.Size = new Size(110, 27);
            buttonAddSegment.TabIndex = 16;
            buttonAddSegment.Text = "Dod&aj odcinek";
            buttonAddSegment.UseVisualStyleBackColor = true;
            buttonAddSegment.Click += buttonAddSegment_Click;
            //
            // buttonRemoveSegment
            //
            buttonRemoveSegment.Location = new Point(338, 417);
            buttonRemoveSegment.Name = "buttonRemoveSegment";
            buttonRemoveSegment.Size = new Size(110, 27);
            buttonRemoveSegment.TabIndex = 17;
            buttonRemoveSegment.Text = "&Usuń odcinek";
            buttonRemoveSegment.UseVisualStyleBackColor = true;
            buttonRemoveSegment.Click += buttonRemoveSegment_Click;
            //
            // buttonOk
            //
            buttonOk.Location = new Point(292, 482);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(75, 27);
            buttonOk.TabIndex = 18;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            //
            // buttonCancel
            //
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(373, 482);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 27);
            buttonCancel.TabIndex = 19;
            buttonCancel.Text = "Anuluj";
            buttonCancel.UseVisualStyleBackColor = true;
            //
            // AddSourceForm
            //
            AcceptButton = buttonOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 521);
            Controls.Add(labelFile);
            Controls.Add(textBoxFile);
            Controls.Add(buttonBrowse);
            Controls.Add(labelName);
            Controls.Add(textBoxName);
            Controls.Add(labelX);
            Controls.Add(numericX);
            Controls.Add(labelZ);
            Controls.Add(numericZ);
            Controls.Add(labelStartTime);
            Controls.Add(numericStartTime);
            Controls.Add(labelGain);
            Controls.Add(numericGain);
            Controls.Add(labelReferenceDistance);
            Controls.Add(numericReferenceDistance);
            Controls.Add(checkBoxLoop);
            Controls.Add(labelSegments);
            Controls.Add(listSegments);
            Controls.Add(labelDirection);
            Controls.Add(textBoxDirection);
            Controls.Add(labelSpeed);
            Controls.Add(textBoxSpeed);
            Controls.Add(labelEndTime);
            Controls.Add(textBoxEndTime);
            Controls.Add(buttonAddSegment);
            Controls.Add(buttonRemoveSegment);
            Controls.Add(buttonOk);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddSourceForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj źródło";
            ((System.ComponentModel.ISupportInitialize)numericX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZ).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericStartTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericGain).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericReferenceDistance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolTip toolTip;
        private Label labelFile;
        private TextBox textBoxFile;
        private Button buttonBrowse;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelX;
        private NumericUpDown numericX;
        private Label labelZ;
        private NumericUpDown numericZ;
        private Label labelStartTime;
        private NumericUpDown numericStartTime;
        private Label labelGain;
        private NumericUpDown numericGain;
        private Label labelReferenceDistance;
        private NumericUpDown numericReferenceDistance;
        private CheckBox checkBoxLoop;
        private Label labelSegments;
        private ListBox listSegments;
        private Label labelDirection;
        private TextBox textBoxDirection;
        private Label labelSpeed;
        private TextBox textBoxSpeed;
        private Label labelEndTime;
        private TextBox textBoxEndTime;
        private Button buttonAddSegment;
        private Button buttonRemoveSegment;
        private Button buttonOk;
        private Button buttonCancel;
    }
}
