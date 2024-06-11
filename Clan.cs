using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekat
{
    internal class Clan
    {
        public string ime {  get; set; }   
        public string prezime {  get; set; } 
        public int godiste { get; set; }    
        public string sport {  get; set; }  
        public string trener {  get; set; } 
        public Clan(string ime, string prezime, int godiste, string sport, string trener)
        {
            this.ime = ime;
            this.prezime = prezime;
            this.godiste = godiste;
            this.sport = sport;
            this.trener = trener;
        }   
    }
}
