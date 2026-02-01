using System;
using System.Windows.Forms;
using System.Xml;

namespace rentalapp
{
    public partial class Postavke : Form
    {
        private const string XmlFilePath = "C:\\Users\\Dcamo\\source\\repos\\rentalapp\\rentalapp\\Korisnici.xml";
        private XmlDocument xmlDoc;
        private string fixedSalt = "fiksnaSol";

        public Postavke()
        {
            InitializeComponent();

            dataGridViewUsers.Columns.Add("KorisnickoIme", "Korisničko ime");

            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                xmlDoc = new XmlDocument();
                xmlDoc.Load(XmlFilePath);

                dataGridViewUsers.Rows.Clear();

                XmlNodeList userNodes = xmlDoc.SelectNodes("//korisnik");
                foreach (XmlNode userNode in userNodes)
                {
                    string username = userNode.SelectSingleNode("korisnicko_ime").InnerText;
                    dataGridViewUsers.Rows.Add(username);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja korisnika: " + ex.Message);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers.SelectedRows.Count > 0)
                {
                    string usernameToUpdate = dataGridViewUsers.SelectedRows[0].Cells["KorisnickoIme"].Value.ToString();

                    XmlNode userNodeToUpdate = xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{usernameToUpdate}']");

                    if (userNodeToUpdate != null)
                    {
                        string existingHash = userNodeToUpdate.SelectSingleNode("hash_lozinke").InnerText;


                        string updatedHash = CalculateSHA256HashWithSalt(textPassword.Text, fixedSalt);


                        userNodeToUpdate.SelectSingleNode("hash_lozinke").InnerText = updatedHash;
                        xmlDoc.Save(XmlFilePath);
                        MessageBox.Show("Podaci korisnika su uspješno ažurirani.");
                        LoadUsers();
                    }
                }
                else
                {
                    MessageBox.Show("Odaberite korisnika za ažuriranje.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom ažuriranja korisnika: " + ex.Message);
            }
        }

        private string CalculateSHA256HashWithSalt(string input, string salt)
        {
            string combinedInput = input + salt;
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(combinedInput));
                System.Text.StringBuilder builder = new System.Text.StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUsers.SelectedRows.Count > 0)
                {
                    string usernameToDelete = dataGridViewUsers.SelectedRows[0].Cells["KorisnickoIme"].Value.ToString();

                    XmlNode userNodeToDelete = xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{usernameToDelete}']");

                    if (userNodeToDelete != null)
                    {
                        xmlDoc.DocumentElement.RemoveChild(userNodeToDelete);
                        xmlDoc.Save(XmlFilePath);
                        MessageBox.Show("Korisnik uspješno obrisan.");
                        LoadUsers();
                    }
                }
                else
                {
                    MessageBox.Show("Odaberite korisnika za brisanje.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom brisanja korisnika: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }

        private void Postavke_Load(object sender, EventArgs e)
        {

        }
    }
}