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
            gridSegments = new DataGridView();
            columnDirection = new DataGridViewTextBoxColumn();
            columnSpeed = new DataGridViewTextBoxColumn();
            columnEndTime = new DataGridViewTextBoxColumn();
            buttonOk = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZ).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericStartTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericGain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericReferenceDistance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSegments).BeginInit();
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
            labelReferenceDistance.Text = "Odległość o&dniesienia [m]:";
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
            labelSegments.Text = "&Odcinki ruchu. Postój: prędkość 0 i czas końca (kierunek można zostawić pusty). Pusta tabela = źródło stoi do końca sceny, ale scena z samych takich źródeł trwa 0 s.";
            //
            // gridSegments
            //
            gridSegments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridSegments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSegments.Columns.AddRange(new DataGridViewColumn[] { columnDirection, columnSpeed, columnEndTime });
            gridSegments.Location = new Point(12, 298);
            gridSegments.Name = "gridSegments";
            gridSegments.Size = new Size(436, 132);
            gridSegments.TabIndex = 9;
            //
            // columnDirection
            //
            columnDirection.HeaderText = "Kierunek [°]";
            columnDirection.Name = "columnDirection";
            //
            // columnSpeed
            //
            columnSpeed.HeaderText = "Prędkość [m/s]";
            columnSpeed.Name = "columnSpeed";
            //
            // columnEndTime
            //
            columnEndTime.HeaderText = "Czas końca [s]";
            columnEndTime.Name = "columnEndTime";
            //
            // buttonOk
            //
            buttonOk.Location = new Point(292, 440);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(75, 27);
            buttonOk.TabIndex = 10;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            //
            // buttonCancel
            //
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(373, 440);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 27);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Anuluj";
            buttonCancel.UseVisualStyleBackColor = true;
            //
            // AddSourceForm
            //
            AcceptButton = buttonOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 479);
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
            Controls.Add(gridSegments);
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
            ((System.ComponentModel.ISupportInitialize)gridSegments).EndInit();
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
        private DataGridView gridSegments;
        private DataGridViewTextBoxColumn columnDirection;
        private DataGridViewTextBoxColumn columnSpeed;
        private DataGridViewTextBoxColumn columnEndTime;
        private Button buttonOk;
        private Button buttonCancel;
    }
}
