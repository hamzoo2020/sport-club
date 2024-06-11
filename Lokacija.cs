using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat
{
    internal class Lokacija
    {
        public string naziv {  get; set; }  
        public string adresa {  get; set; } 
        public string opis {  get; set; }
        public Lokacija(string naziv, string adresa, string opis)
        {
            this.naziv = naziv;
            this.adresa = adresa;
            this.opis = opis;
        }   
    }
}
