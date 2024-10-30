using AdressbokInlämningsuppgift.Classes;
using System.Diagnostics.Contracts;
using System;
using System.Windows.Forms;
using System.Diagnostics.Eventing.Reader;

namespace AdressbokInlämningsuppgift
{
    public partial class FormList : Form
    {
        public FormList()
        {
            InitializeComponent();
            UppdateraListBox();
            ClearTextFields();
        }


        public void buttonLäggaTill_Click(object sender, EventArgs e)
        {
            var nyKontakt = new Kontakt(textBoxNamn.Text, textBoxAdress.Text, textBoxPostnummer.Text, textBoxPostort.Text, textBoxTelefon.Text, textBoxEpost.Text);
            KontaktService.LäggTillKontakt(nyKontakt);
            UppdateraListBox();  // Actualizar ListBox
            ClearTextFields();
        }

        public void buttonSök_Click(object sender, EventArgs e)
        {
            string searchConditions = textBoxSearchWord.Text;

            string file = @"C:\Users\manue\Desktop\File\lista.txt";

            listBoxListResult.Items.Clear();

            using (StreamReader reader = new StreamReader(file))
            {
                string nameRow;

                while ((nameRow = reader.ReadLine()) != null)
                {
                    if (nameRow.ToLower().Contains(searchConditions.ToLower()))
                    {
                        listBoxListResult.Items.Add(nameRow);
                    }
                }
            }
        }


        public void buttonUppdatera_Click(object sender, EventArgs e)

        {

            int selectedPerson = listBoxListResult.SelectedIndex;

            var uppdateradKontakt = new Kontakt(textBoxNamn.Text,
                textBoxAdress.Text,
                textBoxPostnummer.Text,
                textBoxPostort.Text,
                textBoxTelefon.Text,
                textBoxEpost.Text);
            string FilePath = @"C:\Users\manue\Desktop\File\lista.txt";
            List<string> contacts = new List<string>();
            using (StreamReader reader = new StreamReader(FilePath))
            {
                string row;
                while ((row = reader.ReadLine()) != null)
                {
                    contacts.Add(row);
                }
            }

            int index = selectedPerson;
            if (index != -1)
            {
                contacts[index] = uppdateradKontakt.ToString();
            }

            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (string contact in contacts)
                {
                    writer.WriteLine(contact);
                }
            }
            UppdateraListBox();
            ClearTextFields();


        }


        public void buttonTaBort_Click(object sender, EventArgs e)
        {
            if (listBoxListResult.SelectedItem != null)
            {
                string selectedPerson = listBoxListResult.SelectedItem.ToString();
                var valdKontakt = listBoxListResult.SelectedItem.ToString().Split(',')[0];  // Solo tomar el nombre
                KontaktService.TaBortKontakt(valdKontakt);
                UppdateraListBox();
                ClearTextFields();
            }
        }

        // Actualizar ListBox
        public void UppdateraListBox()
        {
            listBoxListResult.Items.Clear();
            var kontakter = KontaktService.LaddaKontakter();
            foreach (var kontakt in kontakter)
            {
                listBoxListResult.Items.Add($"{kontakt.Name}, {kontakt.Address}, {kontakt.
                    Zipcode}, {kontakt.Postaladdress}, {kontakt.Phone}, {kontakt.Epost}");
            }


        }

        private void listBoxSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> selectedContact = new List<string>(listBoxListResult.SelectedItem.ToString().Split(","));

            textBoxNamn.Text = selectedContact[0];
            textBoxAdress.Text = selectedContact[1];
            textBoxPostnummer.Text = selectedContact[3];
            textBoxPostort.Text = selectedContact[2];
            textBoxTelefon.Text = selectedContact[4];
            textBoxEpost.Text = selectedContact[5];
        }

        public void ClearTextFields()
        {
            textBoxNamn.Clear();
            textBoxAdress.Clear();
            textBoxPostnummer.Clear();
            textBoxPostort.Clear();
            textBoxTelefon.Clear();
            textBoxEpost.Clear();
        }

       
    }

}


