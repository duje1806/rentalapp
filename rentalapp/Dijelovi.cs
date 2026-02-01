using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using racunanje;

namespace rentalapp
{
    public partial class Dijelovi : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Dcamo\\Documents\\rentacar.mdf;Integrated Security=True;Connect Timeout=30";

        public Dijelovi()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string sqlQuery = "SELECT * FROM Dijelovi";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sqlQuery, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridViewDijelovi.DataSource = table;
            }
        }

        private void buttonDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxNaziv.Text) || string.IsNullOrEmpty(textBoxKolicina.Text) || string.IsNullOrEmpty(textBoxCijena.Text))
            {
                MessageBox.Show("Sva polja moraju biti popunjena!");
                return;
            }

            string sqlQuery = "INSERT INTO Dijelovi (Naziv, Kolicina, Cijena) VALUES (@Naziv, @Kolicina, @Cijena)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(sqlQuery, connection);
                command.Parameters.AddWithValue("@Naziv", textBoxNaziv.Text);
                command.Parameters.AddWithValue("@Kolicina", textBoxKolicina.Text);
                command.Parameters.AddWithValue("@Cijena", textBoxCijena.Text);

                connection.Open();
                command.ExecuteNonQuery();
            }

            LoadData();
        }

        private void buttonUredi_Click(object sender, EventArgs e)
        {
            if (dataGridViewDijelovi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nijedan red nije odabran!");
                return;
            }

            string sqlQuery = "UPDATE Dijelovi SET Naziv = @Naziv, Kolicina = @Kolicina, Cijena = @Cijena WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(sqlQuery, connection);
                command.Parameters.AddWithValue("@Id", dataGridViewDijelovi.SelectedRows[0].Cells["Id"].Value);
                command.Parameters.AddWithValue("@Naziv", textBoxNaziv.Text);
                command.Parameters.AddWithValue("@Kolicina", textBoxKolicina.Text);
                command.Parameters.AddWithValue("@Cijena", textBoxCijena.Text);

                connection.Open();
                command.ExecuteNonQuery();
            }

            LoadData();
        }

        private void buttonIzbrisi_Click(object sender, EventArgs e)
        {
            if (dataGridViewDijelovi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nijedan red nije odabran!");
                return;
            }

            int id = (int)dataGridViewDijelovi.SelectedRows[0].Cells["Id"].Value;
            string sqlQuery = "DELETE FROM Dijelovi WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(sqlQuery, connection);
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }

            LoadData();
        }

        private void textBoxId_TextChanged(object sender, EventArgs e)
        {
        }

        private void Dijelovi_Load(object sender, EventArgs e)
        {
        }

        private void buttonIzracunaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxKolicina.Text) || string.IsNullOrEmpty(textBoxCijena.Text))
            {
                MessageBox.Show("Unesite cijenu i količinu!");
                return;
            }

            double cijena = double.Parse(textBoxCijena.Text);
            int kolicina = int.Parse(textBoxKolicina.Text);
            double ukupnaCijena = MyMathFunctions.IzracunajUkupnuCijenu(cijena, kolicina);

            MessageBox.Show("Ukupna cijena je: " + ukupnaCijena.ToString("C"));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PocetnaForm poce = new PocetnaForm();
            poce.Show();
        }

        private void dataGridViewDijelovi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.dataGridViewDijelovi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDijelovi_CellClick);

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewDijelovi.Rows[e.RowIndex];
                textBoxNaziv.Text = row.Cells["Naziv"].Value.ToString();
                textBoxKolicina.Text = row.Cells["Kolicina"].Value.ToString();
                textBoxCijena.Text = row.Cells["Cijena"].Value.ToString();
            }
        }
    }
}
