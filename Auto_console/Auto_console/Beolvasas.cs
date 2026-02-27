using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto_console
{
    public class Beolvasas
    {
        public int Kolcsonzes_szama { get; set; }
        public string Ugyfel { get; set; }
        public string Rendszam { get; set; }
        public string Automarka { get; set; }
        public string Automodell { get; set; }
        public int Napi_dij { get; set; }
        public DateTime Mettol { get; set; }
        public DateTime Meddig { get; set; }

        public Beolvasas(int kolcsonzes_szama, string ugyfel, string rendszam, string automarka, string automodell, int napi_dij, DateTime mettol, DateTime meddig)
        {
            Kolcsonzes_szama = kolcsonzes_szama;
            Ugyfel = ugyfel;
            Rendszam = rendszam;
            Automarka = automarka;
            Automodell = automodell;
            Napi_dij = napi_dij;
            Mettol = mettol;
            Meddig = meddig;
        }

        public int Idotartam => (Meddig - Mettol).Days + 1;
        public int TeljesDij => Idotartam * Napi_dij;
    }
}
