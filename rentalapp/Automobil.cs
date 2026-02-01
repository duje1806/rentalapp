using System;
using System.Drawing;

namespace rentalapp
{
    public class Automobil
    {
        public string Registracija { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Godina_Proizvodnje { get; set; }
        public string OsnovnaCijena { get; set; }
        public int Porez { get; set; }
        public string Dostupnost { get; set; }
        public byte[] BlobSadrzaj { get; set; }
        public Image Slika { get; set; }


        public Automobil(string registracija, string marka, string model, int godinaProizvodnje, string cijena, int porez, string dostupnost)
        {
            Registracija = registracija;
            Marka = marka;
            Model = model;
            Godina_Proizvodnje = godinaProizvodnje;
            OsnovnaCijena = cijena;
            Porez = porez;
            Dostupnost = dostupnost;
        }

        public void PrikaziDetalje()
        {
            Console.WriteLine($"Marka: {Marka}, Model: {Model}, Godina proizvodnje: {Godina_Proizvodnje}, Cijena: {OsnovnaCijena}, Porez: {Porez}, Dostupnost: {Dostupnost}");
        }

        public string ProveriDostupnost()
        {
            if (Dostupnost == "Da")
            {
                return "Automobil je dostupan.";
            }
            else
            {
                return "Automobil nije dostupan.";
            }
        }
    }
}
