using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using FastReport;
using FastReport.Data;
using FastReport.Editor;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Linq;




namespace rentalapp
{
    public partial class Automobili : Form
    {
        private List<Automobil> automobili = new List<Automobil>();
        private const string FixedSalt = "moja_fiksna_sol";
        delegate void UpdateProgressBarDelegate(int value);
        public Automobili()
        {
            InitializeComponent();
        }




        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dcamo\Documents\rentacar.mdf;Integrated Security=True;Connect Timeout=30");

        public class Automobil
        {
            public string Registracija { get; set; }
            public string Marka { get; set; }
            public string Model { get; set; }
            public int GodinaProizvodnje { get; set; }
            public double Cijena { get; set; }
            public string Dostupnost { get; set; }
            public double Porez { get; set; } 
            public double OsnovicaSaPorezom
            {
                get { return Cijena * (1 + Porez / 100); }
            }


            public Automobil()
            {
            }

            public Automobil(string registracija, string marka, string model, int godinaProizvodnje, double cijena, string dostupnost, double porez)
            {
                Registracija = registracija;
                Marka = marka;
                Model = model;
                GodinaProizvodnje = godinaProizvodnje;
                Cijena = cijena;
                Dostupnost = dostupnost;
                Porez = porez;
            }
        }



        private byte[] CitajSlikuIzBaze(string registracija)
        {
            byte[] slikaBytes = null;
            string query = "SELECT [BlobSadrzaj] FROM [Auti] WHERE [Registracija] = @registracija";

            using (SqlCommand cmd = new SqlCommand(query, Con))
            {
                cmd.Parameters.AddWithValue("@registracija", registracija);
                Con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.SequentialAccess))
                {
                    if (reader.Read())
                    {
                        if (!reader.IsDBNull(0))
                        {
                            long bytesRead = 0;
                            const int bufferSize = 4096;
                            byte[] buffer = new byte[bufferSize];

                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                using (Stream stream = reader.GetStream(0))
                                {
                                    do
                                    {
                                        bytesRead = stream.Read(buffer, 0, bufferSize);
                                        memoryStream.Write(buffer, 0, (int)bytesRead);
                                    } while (bytesRead > 0);

                                    slikaBytes = memoryStream.ToArray();
                                }
                            }
                        }
                    }
                }
                Con.Close();
            }

            return slikaBytes;
        }

        private void PisiSlikuUBazu(string registracija, byte[] slikaBytes)
        {
            string query = "UPDATE [Auti] SET [BlobSadrzaj] = @slika WHERE [Registracija] = @registracija";

            using (SqlCommand cmd = new SqlCommand(query, Con))
            {
                cmd.Parameters.AddWithValue("@registracija", registracija);
                cmd.Parameters.AddWithValue("@slika", slikaBytes);
                Con.Open();
                cmd.ExecuteNonQuery();
                Con.Close();
            }
        }

        private void UpdateProgressBar(int value)
        {
            if (progressBar.InvokeRequired)
            {
                Invoke(new UpdateProgressBarDelegate(UpdateProgressBar), value);
            }
            else
            {
                progressBar.Value = value;

                progressBar.ForeColor = Color.Red;

                progressBar.CreateGraphics().DrawString(value.ToString() + "%", new Font("Arial", 8), Brushes.Black, new PointF(progressBar.Width / 2 - 10, progressBar.Height / 2 - 7));
            }
        }

        private int progressValue = 0;

        private void ThreadMethod()
        {
          
            UpdateProgressBar(progressValue);
        }


        private void popuni(List<Automobil> automobiliPopis = null)
        {
            Con.Open();
            string query = "SELECT Registracija, Marka, Model, [Godina Proizvodnje] AS GodinaProizvodnje, Cijena, Dostupnost, Slika FROM [Auti]";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            if (automobiliPopis != null)
            {
                dataGridView1.DataSource = automobiliPopis;
            }
            else
            {
                dataGridView1.DataSource = ds.Tables[0];
            }
            Con.Close();

           
        }









        private void Automobili_Load(object sender, EventArgs e)
        {
            comboBoxFilter.Items.Add("Da");
            comboBoxFilter.Items.Add("Ne");
            comboBoxFilter.Items.Add("Sve");
            comboBox1.Items.Add("Da");
            comboBox1.Items.Add("Ne");
            dataGridView1.RowTemplate.Height = 300;

            popuni();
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

        private byte[] ConvertImageToByteArray(Image image)
        {
            if (image == null)
                return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TbModel.Text == "" || TbMarka.Text == "" || TbGodina.Text == "" || TbCijena.Text == "")
            {
                MessageBox.Show("Fale informacije");
            }
            else
            {
                try
                {
                    string registracija = TbRegistracija.Text;
                    string marka = TbMarka.Text;
                    string model = TbModel.Text;
                    int godinaProizvodnje = 0;
                    double cijena = double.Parse(TbCijena.Text);
                    string dostupnost = comboBox1.SelectedItem.ToString();

                    if (!int.TryParse(TbGodina.Text, out godinaProizvodnje))
                    {
                        MessageBox.Show("Neispravan format za godinu proizvodnje");
                        return;
                    }

                    byte[] slikaBytes = ConvertImageToByteArray(SlikaPictureBox.Image);

                    Automobil noviAutomobil = new Automobil
                    {
                        Registracija = registracija,
                        Marka = marka,
                        Model = model,
                        GodinaProizvodnje = godinaProizvodnje,
                        Cijena = cijena,
                        Dostupnost = dostupnost
                    };
                    automobili.Add(noviAutomobil);

                    Con.Open();
                    string query = "INSERT INTO [Auti] ([Registracija], [Marka], [Model], [Godina Proizvodnje], [Cijena], [Dostupnost], [Slika]) " +
                                   "VALUES (@registracija, @marka, @model, @godinaProizvodnje, @cijena, @dostupnost, @slika)";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@registracija", registracija);
                    cmd.Parameters.AddWithValue("@marka", marka);
                    cmd.Parameters.AddWithValue("@model", model);
                    cmd.Parameters.AddWithValue("@godinaProizvodnje", godinaProizvodnje);
                    cmd.Parameters.AddWithValue("@cijena", cijena);
                    cmd.Parameters.AddWithValue("@dostupnost", dostupnost);
                    cmd.Parameters.AddWithValue("@slika", (object)slikaBytes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Auto je uspješno dodan");
                    Con.Close();

                    popuni();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (TbModel.Text == "" || TbMarka.Text == "" || TbGodina.Text == "" || TbCijena.Text == "")
            {
                MessageBox.Show("Fale informacije");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "UPDATE [Auti] SET Marka='" + TbMarka.Text + "', Model='" + TbModel.Text + "', Cijena='" + TbCijena.Text + "', [Godina Proizvodnje]='" + TbGodina.Text + "', Dostupnost='" + comboBox1.SelectedItem.ToString() + "' WHERE [Registracija]='" + TbRegistracija.Text + "';";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Auto je uspješno uređen");
                    Con.Close();

                    popuni();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (TbRegistracija.Text == "")
            {
                MessageBox.Show("Nedostaje informacija");
            }
            else
            {
                try
                {
                    string rega = TbRegistracija.Text;

                    Con.Open();
                    string query = "DELETE FROM [Auti] WHERE Registracija='" + rega + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Auto je uspješno izbrisan");
                    }
                    else
                    {
                        MessageBox.Show("Automobil s odabranom registracijom nije pronađen");
                    }

                    Con.Close();
                    popuni();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxFilter.SelectedItem != null)
            {
                string selectedAvailability = comboBoxFilter.SelectedItem.ToString();
                string query;

                if (selectedAvailability == "Da")
                {
                    query = "SELECT * FROM [Auti] WHERE [Dostupnost] = 'Da'";
                }
                else if (selectedAvailability == "Ne")
                {
                    query = "SELECT * FROM [Auti] WHERE [Dostupnost] = 'Ne'";
                }
                else
                {
                    query = "SELECT * FROM [Auti]";
                }

                Con.Open();
                SqlDataAdapter da = new SqlDataAdapter(query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                Con.Close();
            }
            else
            {
                MessageBox.Show("Odaberite dostupnost prije filtriranja.");
            }
        }

        private void btnDodajSliku_Click(object sender, EventArgs e)
        {

        }

        private void buttonNazad_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm form = new PocetnaForm();
            form.Show();
        }

        private async void btnPreuzmi_Click(object sender, EventArgs e)
        {
            string selectedSpeed = comboBox2.SelectedItem?.ToString();
            int downloadSpeedKBps = 0;

            if (selectedSpeed != null)
            {
                switch (selectedSpeed)
                {
                    case "Niska":
                        downloadSpeedKBps = 10;
                        break;
                    case "Srednja":
                        downloadSpeedKBps = 500;
                        break;
                    case "Visoka":
                        downloadSpeedKBps = 1000;
                        break;
                    default:
                        MessageBox.Show("Odaberite brzinu preuzimanja.");
                        return;
                }
            }
            else
            {
                MessageBox.Show("Odaberite brzinu preuzimanja.");
                return;
            }

            string url = "https://drive.google.com/uc?export=download&id=15DKK82mgYJD7ffNh8jwMS7hWJRKDhKdL";
            string destinationPath = "C:\\Users\\Dcamo\\source\\repos\\rentalapp\\rentalapp\\file.pdf";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    using (HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            using (Stream contentStream = await response.Content.ReadAsStreamAsync(),
                                   fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                            {
                                byte[] buffer = new byte[8192];
                                int bytesRead;
                                long totalBytesRead = 0;
                                long totalBytes = response.Content.Headers.ContentLength ?? -1;
                                int bufferSizeKB = buffer.Length / 1024;

                                using (SHA256 sha256 = SHA256.Create())
                                {
                                    byte[] fixedSaltBytes = Encoding.UTF8.GetBytes(FixedSalt);
                                    sha256.TransformBlock(fixedSaltBytes, 0, fixedSaltBytes.Length, null, 0);

                                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                                    {
                                        long startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                                        totalBytesRead += bytesRead;

                                        sha256.TransformBlock(buffer, 0, bytesRead, null, 0);

                                        long elapsedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - startTime;
                                        long expectedTime = bufferSizeKB * 1000 / downloadSpeedKBps;
                                        if (elapsedTime < expectedTime)
                                        {
                                            await Task.Delay((int)(expectedTime - elapsedTime));
                                        }

                                        if (totalBytes > 0)
                                        {
                                            double progress = (double)totalBytesRead / totalBytes * 100;
                                            UpdateProgressBar((int)progress);
                                        }
                                    }

                                    sha256.TransformFinalBlock(buffer, 0, 0);
                                    byte[] hashBytes = sha256.Hash;
                                    string hashString = Convert.ToBase64String(hashBytes);

                                    string potpisFilePath = @"C:\Users\Dcamo\source\repos\rentalapp\rentalapp\Potpis.txt";
                                    File.WriteAllText(potpisFilePath, hashString);

                                    progressBar.CreateGraphics().DrawString("Završeno", new Font("Arial", 8), Brushes.Black, new PointF(progressBar.Width / 2 - 25, progressBar.Height / 2 - 7));
                                    labelProgress.Text = "Progress: 100%";
                                    MessageBox.Show("Datoteka je uspješno preuzeta.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Pogreška prilikom preuzimanja datoteke.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pogreška prilikom preuzimanja datoteke: " + ex.Message);
            }
        }







        private void TbRegistracija_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnSortByPrice_Click(object sender, EventArgs e)
        {
            SortirajPoMarki();
        }
        private void SortirajPoMarki()
        {
           
            DataTable dataTable = (DataTable)dataGridView1.DataSource;

          
            DataView dv = dataTable.DefaultView;
            dv.Sort = "Marka ASC"; 
            DataTable sortedDataTable = dv.ToTable();

           
            dataGridView1.DataSource = sortedDataTable;
        }

        private void TbCijena_TextChanged(object sender, EventArgs e)
        {
            AzurirajPunuCijenu();
        }

        private void textBoxPorez_TextChanged(object sender, EventArgs e)
        {
            AzurirajPunuCijenu();
        }
        private void AzurirajPunuCijenu()
        {
           
            if (double.TryParse(TbCijena.Text, out double cijena) && double.TryParse(textBoxPorez.Text, out double porez))
            {
                
                double punaCijena = cijena * (1 + porez / 100);

               
                TbPunaCijena.Text = punaCijena.ToString();
            }
            else
            {
               
                TbPunaCijena.Text = string.Empty;
            }
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void progressBar_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SlikaPictureBox_Click(object sender, EventArgs e)
        {

        }


        private async void btnProvjeriAutenticnost_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                try
                {
                    string fileHash = await IzracunajPotpisAsync(filePath);

                    string storedHash = File.ReadAllText(@"C:\Users\Dcamo\source\repos\rentalapp\rentalapp\Potpis.txt");

                    if (fileHash == storedHash)
                    {
                        MessageBox.Show("Digitalni potpis je valjan.");
                    }
                    else
                    {
                        MessageBox.Show("Digitalni potpis nije valjan.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Pogreška prilikom provjere digitalnog potpisa: " + ex.Message);
                }
            }
        }

        private async Task<string> IzracunajPotpisAsync(string filePath)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;
                    byte[] fixedSaltBytes = Encoding.UTF8.GetBytes(FixedSalt);

                    sha256.TransformBlock(fixedSaltBytes, 0, fixedSaltBytes.Length, null, 0);

                    while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
                    }

                    sha256.TransformFinalBlock(buffer, 0, 0);
                    byte[] hashBytes = sha256.Hash;
                    return Convert.ToBase64String(hashBytes);
                }
            }
        }







    }
}