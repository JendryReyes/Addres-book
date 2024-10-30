namespace AdressbokInlämningsuppgift
{
    partial class FormList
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
            textBoxNamn = new TextBox();
            textBoxAdress = new TextBox();
            textBoxPostnummer = new TextBox();
            textBoxPostort = new TextBox();
            textBoxTelefon = new TextBox();
            textBoxEpost = new TextBox();
            label1 = new Label();
            textBox7 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            listBoxListResult = new ListBox();
            buttonLäggaTill = new Button();
            buttonTabort = new Button();
            buttonUppdatera = new Button();
            buttonSökKontakter = new Button();
            textBoxSearchWord = new TextBox();
            SuspendLayout();
            // 
            // textBoxNamn
            // 
            textBoxNamn.Location = new Point(157, 109);
            textBoxNamn.Multiline = true;
            textBoxNamn.Name = "textBoxNamn";
            textBoxNamn.Size = new Size(291, 39);
            textBoxNamn.TabIndex = 0;
            // 
            // textBoxAdress
            // 
            textBoxAdress.Location = new Point(157, 194);
            textBoxAdress.Name = "textBoxAdress";
            textBoxAdress.Size = new Size(291, 39);
            textBoxAdress.TabIndex = 1;
            // 
            // textBoxPostnummer
            // 
            textBoxPostnummer.Location = new Point(157, 285);
            textBoxPostnummer.Name = "textBoxPostnummer";
            textBoxPostnummer.Size = new Size(291, 39);
            textBoxPostnummer.TabIndex = 2;
            // 
            // textBoxPostort
            // 
            textBoxPostort.Location = new Point(157, 373);
            textBoxPostort.Name = "textBoxPostort";
            textBoxPostort.Size = new Size(291, 39);
            textBoxPostort.TabIndex = 3;
            // 
            // textBoxTelefon
            // 
            textBoxTelefon.Location = new Point(157, 469);
            textBoxTelefon.Name = "textBoxTelefon";
            textBoxTelefon.Size = new Size(291, 39);
            textBoxTelefon.TabIndex = 4;
            // 
            // textBoxEpost
            // 
            textBoxEpost.Location = new Point(157, 561);
            textBoxEpost.Name = "textBoxEpost";
            textBoxEpost.Size = new Size(291, 39);
            textBoxEpost.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(155, 74);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 6;
            label1.Text = "Name";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(511, 415);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(0, 39);
            textBox7.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(157, 159);
            label2.Name = "label2";
            label2.Size = new Size(98, 32);
            label2.TabIndex = 8;
            label2.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(157, 250);
            label3.Name = "label3";
            label3.Size = new Size(106, 32);
            label3.TabIndex = 9;
            label3.Text = "ZIP code";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(157, 338);
            label4.Name = "label4";
            label4.Size = new Size(164, 32);
            label4.TabIndex = 10;
            label4.Text = "Postal address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(157, 434);
            label5.Name = "label5";
            label5.Size = new Size(82, 32);
            label5.TabIndex = 11;
            label5.Text = "Phone";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(157, 526);
            label6.Name = "label6";
            label6.Size = new Size(81, 32);
            label6.TabIndex = 12;
            label6.Text = "E-mail";
            // 
            // listBoxListResult
            // 
            listBoxListResult.FormattingEnabled = true;
            listBoxListResult.Location = new Point(471, 109);
            listBoxListResult.Name = "listBoxListResult";
            listBoxListResult.Size = new Size(539, 484);
            listBoxListResult.TabIndex = 13;
            listBoxListResult.SelectedIndexChanged += listBoxSearch_SelectedIndexChanged;
            // 
            // buttonLäggaTill
            // 
            buttonLäggaTill.Location = new Point(1029, 234);
            buttonLäggaTill.Name = "buttonLäggaTill";
            buttonLäggaTill.Size = new Size(232, 90);
            buttonLäggaTill.TabIndex = 14;
            buttonLäggaTill.Text = "Add";
            buttonLäggaTill.UseVisualStyleBackColor = true;
            buttonLäggaTill.Click += buttonLäggaTill_Click;
            // 
            // buttonTabort
            // 
            buttonTabort.Location = new Point(1029, 373);
            buttonTabort.Name = "buttonTabort";
            buttonTabort.Size = new Size(232, 90);
            buttonTabort.TabIndex = 15;
            buttonTabort.Text = "Delete";
            buttonTabort.UseVisualStyleBackColor = true;
            buttonTabort.Click += buttonTaBort_Click;
            // 
            // buttonUppdatera
            // 
            buttonUppdatera.Location = new Point(1029, 503);
            buttonUppdatera.Name = "buttonUppdatera";
            buttonUppdatera.Size = new Size(232, 90);
            buttonUppdatera.TabIndex = 16;
            buttonUppdatera.Text = "Update";
            buttonUppdatera.UseVisualStyleBackColor = true;
            buttonUppdatera.Click += buttonUppdatera_Click;
            // 
            // buttonSökKontakter
            // 
            buttonSökKontakter.Location = new Point(1029, 101);
            buttonSökKontakter.Name = "buttonSökKontakter";
            buttonSökKontakter.Size = new Size(232, 90);
            buttonSökKontakter.TabIndex = 17;
            buttonSökKontakter.Text = "Search contacts";
            buttonSökKontakter.UseVisualStyleBackColor = true;
            buttonSökKontakter.Click += buttonSök_Click;
            // 
            // textBoxSearchWord
            // 
            textBoxSearchWord.Location = new Point(1029, 36);
            textBoxSearchWord.Name = "textBoxSearchWord";
            textBoxSearchWord.Size = new Size(232, 39);
            textBoxSearchWord.TabIndex = 18;
            // 
            // FormList
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 772);
            Controls.Add(textBoxSearchWord);
            Controls.Add(buttonSökKontakter);
            Controls.Add(buttonUppdatera);
            Controls.Add(buttonLäggaTill);
            Controls.Add(listBoxListResult);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox7);
            Controls.Add(label1);
            Controls.Add(textBoxEpost);
            Controls.Add(textBoxTelefon);
            Controls.Add(textBoxPostort);
            Controls.Add(textBoxPostnummer);
            Controls.Add(textBoxAdress);
            Controls.Add(textBoxNamn);
            Controls.Add(buttonTabort);
            Name = "FormList";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxNamn;
        private TextBox textBoxAdress;
        private TextBox textBoxPostnummer;
        private TextBox textBoxPostort;
        private TextBox textBoxTelefon;
        private TextBox textBoxEpost;
        private Label label1;
        private TextBox textBox7;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ListBox listBoxListResult;
        private Button buttonLäggaTill;
        private Button buttonTabort;
        private Button buttonUppdatera;
        private Button buttonSökKontakter;
        private TextBox textBoxSearchWord;
    }
}
