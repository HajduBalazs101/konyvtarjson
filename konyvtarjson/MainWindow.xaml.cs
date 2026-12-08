using System.IO;
using System.Text;
using System.Text.Encodings.Web;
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

        public KonyvtarAdatok konyvtarAdatok;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void tablaFrissites(KonyvtarAdatok konyvtarAdatok)
        {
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
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fileba = JsonSerializer.Serialize<KonyvtarAdatok>(konyvtarAdatok, options);
            File.WriteAllText("konyvek.json", fileba);
        }
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string json = File.ReadAllText("konyvek.json");
            konyvtarAdatok = JsonSerializer.Deserialize<KonyvtarAdatok>(json);
            
            tablaFrissites(konyvtarAdatok);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Kiado kiado = new Kiado(kiadoNev.Text, int.Parse(kiadasEv.Text), orszag.Text);
                List<string> szerzokLista = new List<string>(szerzok.Text.Split(','));
                List<string> kategoriakLista = new List<string>(kategoriak.Text.Split(','));

                Konyv ujkonyv = new Konyv(cim.Text, szerzokLista, kiado, int.Parse(oldalszam.Text), kategoriakLista, int.Parse(ar.Text), elkeszult.IsChecked.Value);
                konyvtarAdatok.konyvtar.Add(ujkonyv);

                
                tablaFrissites(konyvtarAdatok);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dgrid.SelectedIndex != -1)
            {
                Konyv kivalasztott = konyvtarAdatok.konyvtar[dgrid.SelectedIndex];
                cim.Text = kivalasztott.cim;
                szerzok.Text = string.Join(", ", kivalasztott.szerzok);
                kiadoNev.Text = kivalasztott.kiado.nev;
                kiadasEv.Text = kivalasztott.kiado.kiadas_ev.ToString();
                orszag.Text = kivalasztott.kiado.orszag;
                oldalszam.Text = kivalasztott.oldalszam.ToString();
                kategoriak.Text = string.Join(", ", kivalasztott.kategoriak);
                ar.Text = kivalasztott.ar.ToString();
                elkeszult.IsChecked = kivalasztott.elkeszult;
            }
            
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            try
            {
                konyvtarAdatok.konyvtar.RemoveAt(dgrid.SelectedIndex);
                tablaFrissites(konyvtarAdatok);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dgrid.SelectedIndex != -1)
            {
                torles(sender, e);
                hozzaadas(sender, e);
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva könyv");
            }
        }
    }
    //kesz
}