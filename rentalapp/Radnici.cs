using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace rentalapp
{
    public partial class Radnici : Form
    {
        public Radnici()
        {
            InitializeComponent();
            btnUpload.Click += btnUpload_Click;
            Load += Korisnici_Load;
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dcamo\Documents\rentacar.mdf;Integrated Security=True;Connect Timeout=30");

        private void popuni()
        {
            try
            {
                Con.Open();
                string query = "select * from [Table]";
                SqlDataAdapter da = new SqlDataAdapter(query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                var ds = new DataSet();
                da.Fill(ds);
                KorisnikDGV.DataSource = ds.Tables[0];
                Con.Close();

                int brojKorisnika = IzracunajBrojKorisnika();
                string brojRijecima = ConvertNumberToWords(brojKorisnika);

                labelBroj.Text = $"Trenutni broj radnika: {brojKorisnika}";
                Klabel2.Text = $"Trenutni broj korisnika: {brojRijecima}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja tablice: " + ex.Message);
                Con.Close();
            }
        }

        private int IzracunajBrojKorisnika()
        {
            return KorisnikDGV.Rows.Count - 1;
        }

        private string EncryptUsername(string username)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                byte[] usernameBytes = Encoding.UTF8.GetBytes(username);
                byte[] encryptedBytes = rsa.Encrypt(usernameBytes, true);
                string encryptedString = Convert.ToBase64String(encryptedBytes);
                return TruncateValue(encryptedString, 255);
            }
        }

        private void KbtnAuto_Click(object sender, EventArgs e)
        {
            if (Uid.Text == "" || Uime.Text == "" || Ulozinka.Text == "")
            {
                MessageBox.Show("Fale informacije");
            }
            else
            {
                try
                {
                    int id = int.Parse(Uid.Text);
                    string username = Uime.Text;
                    string password = Ulozinka.Text;

                    string encryptedUsername = EncryptUsername(username);
                    string truncatedPassword = TruncateValue(password, 100); 

                    Con.Open();
                    string query = "INSERT INTO [Table] (Id, Uname, Pass) VALUES(@Id, @Uname, @Pass)";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Uname", encryptedUsername);
                    cmd.Parameters.AddWithValue("@Pass", truncatedPassword);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Radnik je uspješno dodan");
                    Con.Close();

                    popuni();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    Con.Close();
                }
            }
        }

        private void KbtnCustomer_Click(object sender, EventArgs e)
        {
            if (Uid.Text == "" || Uime.Text == "" || Ulozinka.Text == "")
            {
                MessageBox.Show("Fale informacije");
            }
            else
            {
                try
                {
                    int id = int.Parse(Uid.Text);
                    string username = Uime.Text;
                    string password = Ulozinka.Text;

                    string encryptedUsername = EncryptUsername(username);
                    string truncatedPassword = TruncateValue(password, 100); 

                    Con.Open();
                    string query = "UPDATE [Table] SET Uname=@Uname, Pass=@Pass, Slika=NULL WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Uname", encryptedUsername);
                    cmd.Parameters.AddWithValue("@Pass", truncatedPassword);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Radnik je uspješno uređen");
                    Con.Close();

                    popuni();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    Con.Close();
                }
            }
        }

        private void KbtnRent_Click(object sender, EventArgs e)
        {
            if (Uid.Text == "")
            {
                MessageBox.Show("Nedostaje informacija");
            }
            else
            {
                try
                {
                    int id = int.Parse(Uid.Text);

                    Con.Open();
                    string query = "DELETE FROM [Table] WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Radnik je uspješno izbrisan");
                    Con.Close();
                    popuni();
                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                    Con.Close();
                }
            }
        }

        private string DecryptUsername(string encryptedUsername)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedUsername);
                byte[] decryptedBytes = rsa.Decrypt(encryptedBytes, true);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

        private void Korisnici_Load(object sender, EventArgs e)
        {
            popuni();
        }

       

        private string ConvertNumberToWords(int number)
        {
            string result = "";

            string soapRequest = $@"
        <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://www.dataaccess.com/webservicesserver/"">
            <soapenv:Header/>
            <soapenv:Body>
                <web:NumberToWords>
                    <web:ubiNum>{number}</web:ubiNum>
                </web:NumberToWords>
            </soapenv:Body>
        </soapenv:Envelope>";

            using (HttpClient client = new HttpClient())
            {
                var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");
                HttpResponseMessage response = client.PostAsync("https://www.dataaccess.com/webservicesserver/NumberConversion.wso", content).Result;

                if (response.IsSuccessStatusCode)
                {
                    string soapResponse = response.Content.ReadAsStringAsync().Result;

                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(soapResponse);
                    XmlNamespaceManager manager = new XmlNamespaceManager(xmlDoc.NameTable);
                    manager.AddNamespace("m", "http://www.dataaccess.com/webservicesserver/");
                    XmlNode resultNode = xmlDoc.SelectSingleNode("//m:NumberToWordsResponse/m:NumberToWordsResult", manager);
                    result = resultNode.InnerText;
                }
                else
                {
                    result = "Failed to convert number to words.";
                }
            }

            return result;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg, *.png, *.jpeg)|*.jpg;*.png;*.jpeg";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;
                SlikaPictureBox.Image = Image.FromFile(imagePath);
            }
        }

        private string TruncateValue(string value, int maxLength)
        {
            if (value.Length > maxLength)
            {
                return value.Substring(0, maxLength);
            }
            return value;
        }

        private void KorisnikDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Uid.Text = KorisnikDGV.SelectedRows[0].Cells[0].Value.ToString();
            string encryptedUsername = KorisnikDGV.SelectedRows[0].Cells[1].Value.ToString();
            Uime.Text = DecryptUsername(encryptedUsername);
            Ulozinka.Text = KorisnikDGV.SelectedRows[0].Cells[2].Value.ToString();

            byte[] imageData = (byte[])KorisnikDGV.SelectedRows[0].Cells[3].Value;
            if (imageData != null && imageData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    SlikaPictureBox.Image = Image.FromStream(ms);
                }
            }
            else
            {
                SlikaPictureBox.Image = null;
            }
        }

        private void KorisnikDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = KorisnikDGV.Rows[e.RowIndex];
                Uid.Text = selectedRow.Cells[0].Value.ToString();
                string encryptedUsername = selectedRow.Cells[1].Value.ToString();
                Uime.Text = DecryptUsername(encryptedUsername);
                Ulozinka.Text = selectedRow.Cells[2].Value.ToString();

                byte[] imageData = (byte[])selectedRow.Cells[3].Value;
                if (imageData != null && imageData.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        SlikaPictureBox.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    SlikaPictureBox.Image = null;
                }
            }
        }

        private void buttonNazad_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm pocetna = new PocetnaForm();
            pocetna.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxBrojKorisnika_TextChanged(object sender, EventArgs e)
        {

        }

        private void Klabel2_Click(object sender, EventArgs e)
        {

        }

        private void SlikaPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void labelBroj_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }
    }
}

