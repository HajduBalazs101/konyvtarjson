using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace konyvtarjson
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class KonyvtarAdatok
    {
        public List<Konyv> konyvtar { get; set; }
    }
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public override string? ToString()
        {
            return nev + " (" + orszag + ", " + kiadas_ev + ")";
        }
    }
    public class Konyv
    {
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
    public partial class MainWindow : Window
    {
        

        public MainWindow()
        {
            InitializeComponent();
        }

        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string json = File.ReadAllText("konyvek.json");
            var konyvtarAdatok = JsonSerializer.Deserialize<KonyvtarAdatok>(json);
            dgrid.ItemsSource = konyvtarAdatok.konyvtar.Select(konyv => new
            {
                konyv.cim,
                szerzok = string.Join(", ", konyv.szerzok),
                kiado = konyv.kiado.ToString(),
                konyv.oldalszam,
                kategoriak = string.Join(", ", konyv.kategoriak),
                konyv.ar,
                konyv.elkeszult
            }).ToList();
        }
    }
}