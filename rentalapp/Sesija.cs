using System;

namespace rentalapp
{
    internal class Sesija
    {
        private static string trenutnoPrijavljeniKorisnik;

        public static string TrenutnoPrijavljeniKorisnik
        {
            get { return trenutnoPrijavljeniKorisnik; }
            set { trenutnoPrijavljeniKorisnik = value; }
        }

        public static void PostaviTrenutnogKorisnika(string korisnickoIme)
        {
            TrenutnoPrijavljeniKorisnik = korisnickoIme;
        }

        public static void OdjaviKorisnika()
        {
            TrenutnoPrijavljeniKorisnik = null;
        }

        public static bool KorisnikJePrijavljen()
        {
            return !string.IsNullOrEmpty(TrenutnoPrijavljeniKorisnik);
        }
    }
}
