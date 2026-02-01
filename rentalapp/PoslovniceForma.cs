using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace rentalapp
{
    public partial class PoslovniceForma : Form
    {
        private List<Poslovnica> poslovnice = new List<Poslovnica>();
        private string filePath = @"C:\Users\Dcamo\source\repos\rentalapp\rentalapp\poslovnice.dat";
        private byte[] key = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20 };
        private byte[] IV = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10 };

        public PoslovniceForma()
        {
            InitializeComponent();
            UcitajPoslovniceIzDatoteke();
            PrikaziPoslovnice();
        }

        private void UcitajPoslovniceIzDatoteke()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    using (StreamReader sr = new StreamReader(filePath))
                    {
                        string[] lines = sr.ReadToEnd().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

                        foreach (string line in lines)
                        {
                            string[] parts = line.Split(';');
                            if (parts.Length == 2)
                            {
                                string decryptedAdresa = DecryptString_Aes(parts[1], key, IV);
                                poslovnice.Add(new Poslovnica { Naziv = parts[0], Adresa = decryptedAdresa });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Pogreška prilikom učitavanja poslovnica: " + ex.Message);
                }
            }
        }

        private void SpremiPoslovniceUDatoteku()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    foreach (Poslovnica poslovnica in poslovnice)
                    {
                        string encryptedAdresa = EncryptString_Aes(poslovnica.Adresa, key, IV);
                        sw.WriteLine($"{poslovnica.Naziv};{encryptedAdresa}");
                    }
                }
                MessageBox.Show("Poslovnice su uspješno spremljene.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pogreška prilikom spremanja poslovnica: " + ex.Message);
            }
        }


        private void PrikaziPoslovnice()
        {
            dataGridViewPoslovnice.DataSource = null;
            dataGridViewPoslovnice.DataSource = poslovnice;
        }

        private void buttonDodajPoslovnicu_Click_1(object sender, EventArgs e)
        {
            string naziv = textBoxNaziv.Text;
            string adresa = textBoxAdresa.Text;

            if (!string.IsNullOrEmpty(naziv) && !string.IsNullOrEmpty(adresa))
            {
                poslovnice.Add(new Poslovnica { Naziv = naziv, Adresa = adresa });
                SpremiPoslovniceUDatoteku();

                PrikaziPoslovnice();
                textBoxNaziv.Clear();
                textBoxAdresa.Clear();
            }
            else
            {
                MessageBox.Show("Molimo unesite ispravne podatke za poslovnicu.");
            }
        }


        private async void PoslovniceForma_Load(object sender, EventArgs e)
        {
            await Task.Run(() => UcitajPoslovniceIzDatoteke());
            PrikaziPoslovnice();
        }

        private void buttonUredi_Click(object sender, EventArgs e)
        {
            if (dataGridViewPoslovnice.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewPoslovnice.SelectedRows[0].Index;
               
                if (selectedIndex >= 0 && selectedIndex < poslovnice.Count)
                {
                    string naziv = textBoxNaziv.Text;
                    string adresa = textBoxAdresa.Text;

                    if (!string.IsNullOrEmpty(naziv) && !string.IsNullOrEmpty(adresa))
                    {
                        poslovnice[selectedIndex].Naziv = naziv;
                        poslovnice[selectedIndex].Adresa = adresa;

                        SpremiPoslovniceUDatoteku();

                        PrikaziPoslovnice();

                        textBoxNaziv.Clear();
                        textBoxAdresa.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Molimo unesite ispravne podatke za poslovnicu.");
                    }
                }
                else
                {
                    MessageBox.Show("Odaberite valjanu poslovnicu koju želite urediti.");
                }
            }
            else
            {
                MessageBox.Show("Odaberite poslovnicu koju želite urediti.");
            }
        }


        private void buttonIzbrisi_Click(object sender, EventArgs e)
        {
            if (dataGridViewPoslovnice.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewPoslovnice.SelectedRows[0].Index;
                poslovnice.RemoveAt(selectedIndex);
                SpremiPoslovniceUDatoteku();
                PrikaziPoslovnice();
                textBoxNaziv.Clear();
                textBoxAdresa.Clear();
            }
            else
            {
                MessageBox.Show("Odaberite poslovnicu koju želite izbrisati.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }
        private string EncryptString_Aes(string plainText, byte[] Key, byte[] IV)
        {
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        private string DecryptString_Aes(string cipherText, byte[] Key, byte[] IV)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }
    }
}
