using System;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Xml;

namespace rentalapp
{
    public partial class PrijavaForm : Form
    {
        private const string XmlFilePath = "C:\\Users\\Dcamo\\source\\repos\\rentalapp\\rentalapp\\Korisnici.xml";

        public PrijavaForm()
        {
            InitializeComponent();
        }

        private void btnPrijaviSe_Click(object sender, EventArgs e)
        {
            string korisnickoIme = textUsername.Text;
            string lozinka = textPassword.Text;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(XmlFilePath);


                XmlNode korisnikNode = xmlDoc.SelectSingleNode($"//korisnik[korisnicko_ime='{korisnickoIme}']");

                if (korisnikNode != null)
                {

                    string savedHash = korisnikNode.SelectSingleNode("hash_lozinke").InnerText;
                    string savedSalt = korisnikNode.SelectSingleNode("salt").InnerText;


                    string inputHash = CalculateSHA256HashWithSalt(lozinka, savedSalt);


                    if (inputHash == savedHash)
                    {

                        

                        this.Hide();
                        PocetnaForm main = new PocetnaForm();
                        main.Show();
                    }
                    else
                    {
                        
                    }
                }
                else
                {

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom čitanja XML datoteke: " + ex.Message);
            }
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

        private void PrijavaForm_Load(object sender, EventArgs e)
        {

        }

        private void PrijavaForm_Load_1(object sender, EventArgs e)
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