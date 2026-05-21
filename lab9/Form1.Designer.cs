namespace lab9
{
    partial class Form1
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
        private System.Windows.Forms.Panel panelFields;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.ListBox lstEntries;
        private System.Windows.Forms.Label[] fieldLabels;
        private System.Windows.Forms.TextBox[] fieldTextBoxes;
        private System.Windows.Forms.Label lblFormName;
        private System.Windows.Forms.TextBox txtFormName;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.panelFields = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lstEntries = new System.Windows.Forms.ListBox();
            this.fieldLabels = new System.Windows.Forms.Label[15];
            this.fieldTextBoxes = new System.Windows.Forms.TextBox[15];
            this.SuspendLayout();
            // 
            // panelFields
            // 
            this.panelFields.AutoScroll = true;
            this.panelFields.Location = new System.Drawing.Point(12, 44);
            this.panelFields.Name = "panelFields";
            this.panelFields.Size = new System.Drawing.Size(800, 700);
            this.panelFields.TabIndex = 0;

            // create labels and textboxes with realistic names from formularz
            string[] labels = new string[] {
                "Miejsce i data",
                "Numer albumu",
                "Nazwisko i imię",
                "Semestr, rok",
                "Kierunek i stopień studiów",
                "Przedmiot",
                "Punkty",
                "Prowadzący",
                "Uzasadnienie wniosku",
                "Data i podpis studenta",
                "Decyzja (Wyrażam / nie wyrażam)",
                "Skład komisji - członek 1",
                "Skład komisji - członek 2",
                "Skład komisji - członek 3",
                "Pieczątka i podpis"
            };

            int y = 6;
            for (int i = 0; i < 15; i++)
            {
                var lbl = new System.Windows.Forms.Label();
                lbl.AutoSize = true;
                lbl.Location = new System.Drawing.Point(20, y + 3);
                lbl.Name = "label" + (i + 1);
                lbl.Size = new System.Drawing.Size(80, 15);
                lbl.Text = labels[i];
                this.fieldLabels[i] = lbl;

                var txt = new System.Windows.Forms.TextBox();
                txt.Location = new System.Drawing.Point(300, y);
                txt.Name = "textBox" + (i + 1);
                if (i == 8) // Uzasadnienie - większe pole wielowierszowe
                {
                    txt.Multiline = true;
                    txt.Size = new System.Drawing.Size(500, 80);
                    this.fieldTextBoxes[i] = txt;
                    this.panelFields.Controls.Add(lbl);
                    this.panelFields.Controls.Add(txt);
                    y += 90;
                    continue;
                }
                txt.Size = new System.Drawing.Size(500, 23);
                this.fieldTextBoxes[i] = txt;

                this.panelFields.Controls.Add(lbl);
                this.panelFields.Controls.Add(txt);
                y += 30;
            }

            // Form name label and textbox
            // 
            this.lblFormName = new System.Windows.Forms.Label();
            this.lblFormName.AutoSize = true;
            this.lblFormName.Location = new System.Drawing.Point(12, 12);
            this.lblFormName.Name = "lblFormName";
            this.lblFormName.Size = new System.Drawing.Size(96, 15);
            this.lblFormName.Text = "Nazwa formularza:";

            this.txtFormName = new System.Windows.Forms.TextBox();
            this.txtFormName.Location = new System.Drawing.Point(170, 9);
            this.txtFormName.Name = "txtFormName";
            this.txtFormName.Size = new System.Drawing.Size(350, 23);

            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 750);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 30);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Zapisz do bazy";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(150, 750);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(120, 30);
            this.btnLoad.TabIndex = 2;
            this.btnLoad.Text = "Odczytaj wpisy";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // 
            // lstEntries
            // 
            this.lstEntries.FormattingEnabled = true;
            this.lstEntries.ItemHeight = 15;
            this.lstEntries.Location = new System.Drawing.Point(900, 12);
            this.lstEntries.Name = "lstEntries";
            this.lstEntries.Size = new System.Drawing.Size(280, 700);
            this.lstEntries.TabIndex = 3;
            this.lstEntries.SelectedIndexChanged += new System.EventHandler(this.lstEntries_SelectedIndexChanged);

            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.lblFormName);
            this.Controls.Add(this.txtFormName);
            this.Controls.Add(this.panelFields);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lstEntries);
            this.Name = "Form1";
            this.Text = "Formularz - wpisy";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
