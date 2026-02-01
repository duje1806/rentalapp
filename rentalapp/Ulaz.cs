using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace rentalapp
{
    public partial class Ulaz : Form
    {
        private readonly UdpClient client = new UdpClient();
        private readonly HttpClient httpClient = new HttpClient();
        private string IniFilePath = @"C:\Users\Dcamo\source\repos\rentalapp\rentalapp\config.ini";
        private const string SectionName = "Settings";
        private const string FontSizeKey = "FontSize";
        private const string FontColorKey = "FontColor";
        private const string FontFamilyKey = "FontFamily";
        private const string filePath = "C:\\Users\\Dcamo\\source\\repos\\rentalapp\\rentalapp\\Korisnici.xml"; 
        private const string serverIP = "127.0.0.1";
        private const int serverPort = 12345;

        public Ulaz()
        {
            InitializeComponent();
            GetAndDisplayIPAddressAndLocation();
            ApplyFontSettingsFromIni();
            SendFileToServer();
        }

        private void SendFileToServer()
        {
            try
            {
               
                byte[] fileData = File.ReadAllBytes(filePath);

                
                IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse(serverIP), serverPort);
                client.Send(fileData, fileData.Length, serverEndPoint);

                MessageBox.Show("Datoteka poslana poslužitelju.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom slanja datoteke: " + ex.Message);
            }
            finally
            {
                client.Close();
            }
        }

        private async void GetAndDisplayIPAddressAndLocation()
        {
            try
            {
                string ip = await httpClient.GetStringAsync("https://api.ipify.org");
                string locationInfo = await httpClient.GetStringAsync($"http://ip-api.com/json/{ip}");
                JObject locationData = JObject.Parse(locationInfo);

                string city = locationData["city"].ToString();
                string region = locationData["regionName"].ToString();
                string country = locationData["country"].ToString();

                labelIP.Text = $"My public IP address is: {ip}\nLocation: {city}, {region}, {country}";
            }
            catch (Exception ex)
            {
               
                labelIP.Text = $"Error: {ex.Message}";
            }
        }

        private void ApplyFontSettingsFromIni()
        {
            try
            {
                var iniFile = new IniFile(IniFilePath);
                var fontSizeStr = iniFile.Read(FontSizeKey, SectionName);
                var fontColorStr = iniFile.Read(FontColorKey, SectionName);
                var fontFamilyStr = iniFile.Read(FontFamilyKey, SectionName);

                if (!string.IsNullOrEmpty(fontSizeStr) && int.TryParse(fontSizeStr, out int fontSize))
                {
                    
                    SetFontSizeForControls(this.Controls, fontSize);
                }

                if (!string.IsNullOrEmpty(fontColorStr))
                {
                   
                    SetFontColor(fontColorStr);
                }

                if (!string.IsNullOrEmpty(fontFamilyStr))
                {
                  
                    SetFontFamily(fontFamilyStr);
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Došlo je do greške prilikom primjene postavki fonta iz INI datoteke: " + ex.Message);
            }
        }

        private void SetFontSizeForControls(Control.ControlCollection controls, int fontSize)
        {
            foreach (Control control in controls)
            {
                control.Font = new System.Drawing.Font(control.Font.FontFamily, fontSize, control.Font.Style);
                if (control.HasChildren)
                {
                    SetFontSizeForControls(control.Controls, fontSize);
                }
            }
        }

        private void ShowEmbeddedIcon()
        {
            try
            {
                
                string resourcePath = @"C:\Users\Dcamo\source\repos\ikonica\ikonica\bin\Debug\Resources\Cabriolet_Red_icon-icons.com_54906.ico";

               
                using (Stream stream = File.OpenRead(resourcePath))
                {
                    Icon icon = new Icon(stream);

                   
                    pictureBox1.Image = icon.ToBitmap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom učitavanja ikone: " + ex.Message);
            }
        }

        private void Ulaz_Load(object sender, EventArgs e)
        {
            ShowEmbeddedIcon();
        }

        private void SetFontColor(string colorName)
        {
            try
            {
                Color color = Color.FromName(colorName);
                this.ForeColor = color;
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Došlo je do greške prilikom postavljanja boje fonta: " + ex.Message);
            }
        }

        private void SetFontFamily(string fontFamily)
        {
            try
            {
                this.Font = new Font(fontFamily, this.Font.Size, this.Font.Style);
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Došlo je do greške prilikom postavljanja vrste fonta: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PrijavaForm prijavaForm = new PrijavaForm();
            prijavaForm.Show();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegistracijaForm rega = new RegistracijaForm();
            rega.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Ulaz_Load_1(object sender, EventArgs e)
        {

        }
    }
}
