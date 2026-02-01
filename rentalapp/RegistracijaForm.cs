using System;
using System.Text;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using SecurityLibrary;
using System.Drawing;

namespace rentalapp
{
    public partial class RegistracijaForm : Form
    {
        private const string XmlFilePath = "C:\\Users\\Dcamo\\source\\repos\\rentalapp\\rentalapp\\Korisnici.xml";
        private const string FixedSalt = "fiksnaSol";

        public RegistracijaForm()
        {
            InitializeComponent();
        }

        public XmlNodeList DohvatiSveKorisnike()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(XmlFilePath);
            return xmlDoc.SelectNodes("//korisnik");
        }
        private void textPassword_TextChanged(object sender, EventArgs e)
        {
            string lozinka = textPassword.Text;

            if (!string.IsNullOrEmpty(lozinka))
            {
                int score = PasswordStrengthChecker.CalculatePasswordStrength(lozinka);
                labelPasswordStrength.Text = GetPasswordStrengthText(score);
            }
            else
            {
                labelPasswordStrength.Text = string.Empty;
            }
        }


        private string GetPasswordStrengthText(int score)
        {
            if (score < 10)
            {
                return "Slaba";
            }
            else if (score < 20)
            {
                return "Umjerena";
            }
            else
            {
                return "Jaka";
            }
        }


        public XmlNode DohvatiKorisnika(string korisnickoIme)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(XmlFilePath);
            return xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{korisnickoIme}']");
        }

        public void ObrisiKorisnika(string korisnickoIme)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(XmlFilePath);
            XmlNode korisnikNode = xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{korisnickoIme}']");
            if (korisnikNode != null)
            {
                xmlDoc.DocumentElement.RemoveChild(korisnikNode);
                xmlDoc.Save(XmlFilePath);
            }
        }
        private void btnRegistrirajSe_Click(object sender, EventArgs e)
        {
            string korisnickoIme = textUsername.Text;
            string lozinka = textPassword.Text;

            try
            {

                if (string.IsNullOrEmpty(korisnickoIme) || string.IsNullOrEmpty(lozinka))
                {
                    MessageBox.Show("Unesite korisničko ime i lozinku.");
                    return;
                }

                string salt = FixedSalt;

                string hashLozinke = CalculateSHA256HashWithSalt(lozinka, salt);

                ThreadPool.QueueUserWorkItem(state =>
                {
                    try
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.Load(XmlFilePath);

                        XmlNode korisnikNode = xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{korisnickoIme}']");

                        if (korisnikNode != null)
                        {

                            this.Invoke((MethodInvoker)delegate
                            {
                                MessageBox.Show("Korisničko ime već postoji. Odaberite drugo korisničko ime.");
                            });
                            return;
                        }


                        XmlElement noviKorisnik = xmlDoc.CreateElement("korisnik");

                        XmlElement korisnickoImeElement = xmlDoc.CreateElement("korisnicko_ime");
                        korisnickoImeElement.InnerText = korisnickoIme;
                        noviKorisnik.AppendChild(korisnickoImeElement);

                        XmlElement lozinkaElement = xmlDoc.CreateElement("hash_lozinke");
                        lozinkaElement.InnerText = hashLozinke;
                        noviKorisnik.AppendChild(lozinkaElement);

                        XmlElement saltElement = xmlDoc.CreateElement("salt");
                        saltElement.InnerText = salt;
                        noviKorisnik.AppendChild(saltElement);


                        xmlDoc.DocumentElement.AppendChild(noviKorisnik);
                        xmlDoc.Save(XmlFilePath);


                        this.Invoke((MethodInvoker)delegate
                        {
                            MessageBox.Show("Registracija uspješna!");
                            this.Close();
                        });
                    }
                    catch (Exception ex)
                    {

                        this.Invoke((MethodInvoker)delegate
                        {
                            MessageBox.Show("Greška prilikom registracije: " + ex.Message);
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom registracije: " + ex.Message);
            }
            this.Hide();
            Ulaz u = new Ulaz();
            u.Show();
        }


        private string CalculateSHA256HashWithSalt(string input, string salt)
        {

            string combinedInput = input + salt;


            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combinedInput));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void RegistracijaForm_Load(object sender, EventArgs e)
        {

        }

        private void Postavke_Click(object sender, EventArgs e)
        {
            this.Hide();
            Postavke post = new Postavke();
            post.Show();
        }

        private void labelPasswordStrength_Click(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void RegistracijaForm_Load_1(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup_1(object sender, PopupEventArgs e)
        {

        }

        private void labelPasswordStrength_Click_1(object sender, EventArgs e)
        {

        }

        private void Postavke_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Ulaz ul = new Ulaz();
            ul.Show();

        }
    }
}