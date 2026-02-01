using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Net.Sockets;
using System.IO;
using System.Reflection;
using System.Globalization;
using System.Threading;
using Microsoft.Win32;
using IniParser;
using IniParser.Model;
using System.Media;

namespace rentalapp
{
    public partial class PocetnaForm : Form
    {
        private string apiKey = "e3350db0c0684799f2e86856575c890c";

        public PocetnaForm()
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("hr-HR");
            InitializeComponent();
            LoadSettingsFromRegistry();
            SetLanguage();
           

        }

        private void LoadSettingsFromRegistry()
        {
            SetBackgroundImageFromRegistry();
            SetAppThemeFromRegistry();
            SetNotificationSoundFromRegistry();
        }

        private void buttonOdaberiSliku_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Slike|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedImagePath = openFileDialog.FileName;
                this.BackgroundImage = Image.FromFile(selectedImagePath);

                SaveSettingToRegistry("BackgroundImagePath", selectedImagePath);
            }
        }

        private void buttonOdaberiZvuk_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Zvukovi|*.wav;*.mp3";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedSoundPath = openFileDialog.FileName;



                SaveSettingToRegistry("NotificationSoundPath", selectedSoundPath);

                PlayNotificationSound();
            }
        }

        private void buttonSvijetlaTema_Click(object sender, EventArgs e)
        {
            PlayNotificationSound();

            this.BackColor = Color.White;


            foreach (Control control in this.Controls)
            {
                control.BackColor = Color.White;

                if (control is Label || control is Button)
                {
                    control.ForeColor = Color.Black;
                }
            }

            SaveSettingToRegistry("AppTheme", "Light");
        }

        private void buttonTamnaTema_Click(object sender, EventArgs e)
        {
            PlayNotificationSound();

            this.BackColor = Color.FromArgb(30, 30, 30);


            foreach (Control control in this.Controls)
            {
                control.BackColor = Color.FromArgb(30, 30, 30);

                if (control is Label || control is Button)
                {
                    control.ForeColor = Color.White;
                }
            }

           
            SaveSettingToRegistry("AppTheme", "Dark");
        }

        private void SaveSettingToRegistry(string key, string value)
        {
            try
            {
                using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\MyApplication"))
                {
                    registryKey?.SetValue(key, value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške prilikom pohrane postavke u registar: " + ex.Message);
            }
        }

        private void SetBackgroundImageFromRegistry()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\MyApplication"))
            {
                if (key != null)
                {
                    string backgroundImagePath = key.GetValue("BackgroundImagePath") as string;
                    if (!string.IsNullOrEmpty(backgroundImagePath))
                    {
                        this.BackgroundImage = Image.FromFile(backgroundImagePath);
                    }
                }
            }
        }

        private void SetAppThemeFromRegistry()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\MyApplication"))
            {
                if (key != null)
                {
                    string appTheme = key.GetValue("AppTheme") as string;
                    if (!string.IsNullOrEmpty(appTheme))
                    {
                        if (appTheme == "Light")
                        {
                            buttonSvijetlaTema.PerformClick(); 
                        }
                        else if (appTheme == "Dark")
                        {
                            buttonTamnaTema.PerformClick(); 
                        }
                    }
                }
            }
        }

        private void SetNotificationSoundFromRegistry()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\MyApplication"))
            {
                if (key != null)
                {
                    string notificationSoundPath = key.GetValue("NotificationSoundPath") as string;
                    if (!string.IsNullOrEmpty(notificationSoundPath))
                    {
                    }
                }
            }
        }

        private void PlayNotificationSound()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\MyApplication"))
            {
                if (key != null)
                {
                    string notificationSoundPath = key.GetValue("NotificationSoundPath") as string;
                    if (!string.IsNullOrEmpty(notificationSoundPath))
                    {

                        try
                        {
                            SoundPlayer player = new SoundPlayer(notificationSoundPath);
                            player.Play();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Došlo je do greške prilikom reprodukcije zvuka: " + ex.Message);
                        }
                    }
                }
            }
        }

     

        private void SetLanguage()
        {
            if (Thread.CurrentThread.CurrentUICulture.Name == "hr-HR")
            {
                // Hrvatski language
                btnAuto.Text = "Automobili";
                btnCustomer.Text = "Radnici";
                btnKorisnik.Text = "Postavke";
                button2.Text = "Poslovnice";
                btnLogout.Text = "Odjava";
                btnEnglish.Text = "Engleski";
                btnHrvatski.Text = "Hrvatski";
                btnRadnici.Text = "Dijelovi";
                buttonOdaberiSliku.Text = "Odaberi sliku:";
                buttonOdaberiZvuk.Text = "Odaberi zvuk:";
                buttonSvijetlaTema.Text = "Svijetla tema";
                buttonTamnaTema.Text = "Tamna tema";
            }
            else
            {
                // English language
                btnAuto.Text = "Cars";
                btnCustomer.Text = "Workers";
                btnKorisnik.Text = "Settings";
                button2.Text = "Branches";
                btnLogout.Text = "Logout";
                btnEnglish.Text = "English";
                btnHrvatski.Text = "Croatian";
                btnRadnici.Text = "Parts";
                buttonOdaberiSliku.Text = "Choose picture:";
                buttonOdaberiZvuk.Text = "Choose sound:";
                buttonSvijetlaTema.Text = "Light theme";
                buttonTamnaTema.Text = "Dark theme";
            }
        }



            private void btnAuto_Click(object sender, EventArgs e)
        {
            this.Hide();
            Automobili automobil = new Automobili();
            automobil.Show();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PocetnaForm_Load(object sender, EventArgs e)
        {
        }

















        private void btnKorisnik_Click(object sender, EventArgs e)
        {
            this.Hide();
            Postavke post = new Postavke();
            post.Show();    
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Ulaz u=new Ulaz();
            u.Show();
        }
        private void SendRequestToServer()
        {
            TcpClient client = new TcpClient();
            client.Connect("localhost", 8888);


            string request = "GetTime";
            byte[] requestData = Encoding.ASCII.GetBytes(request);
            NetworkStream stream = client.GetStream();
            stream.Write(requestData, 0, requestData.Length);


            byte[] responseData = new byte[1024];
            int bytesRead = stream.Read(responseData, 0, responseData.Length);
            string response = Encoding.ASCII.GetString(responseData, 0, bytesRead);

            MessageBox.Show("Trenutno vrijeme na poslužitelju: " + response);

            stream.Close();
            client.Close();
        }


        private void btnPreuzmi_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonSendRequest_Click(object sender, EventArgs e)
        {
            SendRequestToServer();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEnglish_Click_1(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            SetLanguage();
        }

        private void btnHrvatski_Click_1(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("hr-HR");
            SetLanguage();
        }

        private void logoPictureBox_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {
        }

        private void btnRadnici_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dijelovi dijelovi = new Dijelovi();
            dijelovi.Show();
        }





        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Postavke post = new Postavke();
            post.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PoslovniceForma posl = new PoslovniceForma();
            posl.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            Radnici radn = new Radnici();
            radn.Show();
        }
    }

}