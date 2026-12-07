using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    internal class CGiocatore
    {
        public string Nome { get; set; }
        public int Posizione { get; set; }
        public int Turni { get; set; }
        public int Dadi { get; set; }
        public int Casa { get; set; }
        public bool Prigione { get; set; }
        public IBrush Colore { get; set; }

        private static readonly Random rand = new Random();

        public CGiocatore(string n, IBrush col)
        {
            Nome = n;
            Posizione = 0;
            Turni = 0;
            Casa = 0;
            Prigione = false;
            Colore = col;
        }

        public event EventHandler Fine;
        public event EventHandler AggiornaPos;

        public int Tira(int n)
        {
            if (n == -1)
            {
                Dadi = rand.Next(1, 7) + rand.Next(1, 7);     //LANCIO DEI DADI
                n = Dadi;
                Turni++;
            }

            Posizione += n;

            if (Posizione == 63) Fine?.Invoke(this, EventArgs.Empty);
            else if (Posizione > 63) Posizione = 63 - (Posizione - 63);   //RITORNO INDIETRO SE NON BECCO CASELLA

            AggiornaPos?.Invoke(this, EventArgs.Empty); 
            return Posizione;
        }
    }
}
