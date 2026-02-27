using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net.NetworkInformation;
using System.Collections;

namespace Auto_GUI
{
    public partial class FormMain : Form
    {
        public static List<Beolvasas> beolvasasok = new List<Beolvasas>();
        public FormMain()
        {
            InitializeComponent();
            Betoltes();
            dataGridView1.DataSource = beolvasasok;
        }
        private void Betoltes()
        {
            beolvasasok.Clear();

            try
            {
                using (StreamReader sr = new StreamReader("kolcsonzesek.csv"))
                {
                    string sor;

                    sr.ReadLine();

                    while ((sor = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(sor))
                            continue;

                        var adat = sor.Replace("\"", "").Split(';');

                        if (adat.Length == 8)
                        {
                            beolvasasok.Add(new Beolvasas(
                                int.Parse(adat[0]),
                                adat[1],
                                adat[2],
                                adat[3],
                                adat[4],
                                int.Parse(adat[5]),
                                DateTime.Parse(adat[6]),
                                DateTime.Parse(adat[7])
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a betöltés során: " + ex.Message);
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void aSDToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void adatokMegadásaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Adatok_megadasa f2 = new Adatok_megadasa();
            f2.ShowDialog();

            Betoltes();              
            dataGridView1.DataSource = null;  
            dataGridView1.DataSource = beolvasasok; 
        }

        private void kölcsönzésekSzámaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int osszes = beolvasasok.Count;
            MessageBox.Show("Összes kölcsönzés: " + osszes);
        }

        private void legdrágábbKölcsönzésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (beolvasasok.Count == 0)
            {
                MessageBox.Show("Nincs adat.");
                return;
            }

            var maxDij = beolvasasok.Max(x => x.Napi_dij);
            var legdragabb = beolvasasok.First(x => x.Napi_dij == maxDij);

            MessageBox.Show(
                "Legdrágább kölcsönzés:\n" +
                "Ügyfél: " + legdragabb.Ugyfel + "\n" +
                "Autó: " + legdragabb.Automarka + " " + legdragabb.Automodell + "\n" +
                "Napi díj: " + legdragabb.Napi_dij
            );
        }
    

        private void legnépszerűbbAutómárkaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (beolvasasok.Count == 0)
            {
                MessageBox.Show("Nincs adat.");
                return;
            }

            var legpopularis = beolvasasok
                .GroupBy(x => x.Automarka)
                .OrderByDescending(g => g.Count())
                .First();

            MessageBox.Show(
                "Legnépszerűbb autómárka: " + legpopularis.Key + "\n" +
                "Kölcsönzések száma: " + legpopularis.Count()
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string keresettUgyfel = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(keresettUgyfel))
            {
                MessageBox.Show("Kérlek, adj meg egy ügyfél nevet!");
                return;
            }

            var szurtLista = beolvasasok
                .Where(x => x.Ugyfel.IndexOf(keresettUgyfel, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (szurtLista.Count == 0)
            {
                MessageBox.Show("Nincs találat erre az ügyfélre.");
                return;
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = szurtLista;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (beolvasasok.Count == 0)
            {
                MessageBox.Show("Nincs adat a statisztikához.");
                return;
            }

            double atlagNapok = beolvasasok.Average(x => (x.Meddig - x.Mettol).TotalDays + 1);

            double osszesDij = beolvasasok.Sum(x => x.Napi_dij * ((x.Meddig - x.Mettol).TotalDays + 1));

            int dec2025 = beolvasasok.Count(x =>
                x.Mettol.Month == 12 && x.Mettol.Year == 2025
                || x.Meddig.Month == 12 && x.Meddig.Year == 2025);

            string uzenet =
                $"Átlagos kölcsönzés időtartam: {atlagNapok:F1} nap\n" +
                $"Összesített díj: {osszesDij} Ft\n" +
                $"2025. decemberi kölcsönzések száma: {dec2025}";

            MessageBox.Show(uzenet, "Statisztika");
        }
    }
}
