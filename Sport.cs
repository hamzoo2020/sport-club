using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat
{
    internal class Sport
    {
        public string naziv {  get; set; }  
        public string lokacija {  get; set; }   
        public Sport(string naziv, string lokacija)
        {
            this.naziv = naziv;
            this.lokacija = lokacija;
        }   
    }
}
