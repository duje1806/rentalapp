using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace rentalapp
{
    public class Korisnik
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public Korisnik(int id, string username, string password)
        {
            Id = id;
            Username = username;
            Password = password;
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dcamo\Documents\rentacar.mdf;Integrated Security=True;Connect Timeout=30");
        public bool ProvjeriDostupnostKorisnickogImena(string novoKorisnickoIme, int trenutniId)
        {
            bool dostupno = false;

            try
            {
                Con.Open();
                string query = "SELECT COUNT(*) FROM [Table] WHERE Uname = @Username AND Id != @Id";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@Username", novoKorisnickoIme);
                cmd.Parameters.AddWithValue("@Id", trenutniId);
                int brojKorisnika = (int)cmd.ExecuteScalar();
                if (brojKorisnika == 0)
                {
                    dostupno = true;
                }
                Con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom provjere dostupnosti korisničkog imena: " + ex.Message);
                Con.Close();
            }

            return dostupno;
        }



        public void Prijava()
        {
            Console.WriteLine($"Korisnik {Username} se prijavljuje...");
        }

    }
}
