using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat
{
    internal class Trener
    {
        public string ime {  get; set; }    
        public string prezime { get; set; }
        public int godiste {  get; set; } 
        public Trener(string ime, string prezime, int godiste)
        {
            this.ime = ime;
            this.prezime = prezime;
            this.godiste = godiste;

        }   
    }
}
