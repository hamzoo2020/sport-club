using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Projekat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string ClanoviFile = @".\Clanovi.txt";
        private const string TreneriFile = @".\Treneri.txt";
        private const string LokacijeFile = @".\Lokacije.txt";
        private const string SportoviFile = @".\Stortovi.txt";

        public MainWindow()
        {
            InitializeComponent();
        }
        private List<Clan> clanovi = new List<Clan>();  
        private List<Trener> treneri = new List<Trener>();
        private List<Lokacija> lokacije = new List<Lokacija>(); 
        private List<Sport> sportovi = new List<Sport>();
        private void Prikazi_Clanove()
        {

        }


      
    }
}
