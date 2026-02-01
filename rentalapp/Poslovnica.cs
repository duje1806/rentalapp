using System;

namespace rentalapp
{
    [Serializable]
    public class Poslovnica
    {
        public int ID { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
    }
}
