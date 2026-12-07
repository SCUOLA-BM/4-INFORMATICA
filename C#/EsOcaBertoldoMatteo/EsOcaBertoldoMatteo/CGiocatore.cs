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
        public int Turni {  get; set; }
        public int Dadi { get; set; }
        public int Casa { get; set; }
        public bool Prigione { get; set; }


        private static Random rand = new Random(); //un solo Random per tutti i lanci: creandolo a ogni Tira due tiri ravvicinati darebbero lo stesso numero

        public CGiocatore(string n)
        {
            Nome = n;
            Posizione = 0;
            Turni = 0;
            Casa = 0;
            Prigione = false;
        }

        public event EventHandler Fine;

        public int Tira(int? n)
        {
            if (Casa > 0 || Prigione) return Posizione; //fermo in Casa o in Prigione

            if(n != null)
            {
                Posizione += (int)n;
            }
            else
            {
                Dadi = rand.Next(1, 7) + rand.Next(1, 7);     //LANCIO DELLA COPPIA DI DADI (prima era Next(2,13), un numero unico da 2 a 12)
                Posizione += Dadi;
                Turni++;
                if (Turni == 1 && Posizione == 9) Posizione = 63;
            }
            if (Posizione == 63) Fine?.Invoke(this, EventArgs.Empty);
            if (Posizione > 63) Posizione = 63 - (Posizione - 63); //RITORNO INDIETRO SE NON BECCO CASELLA
            return Posizione;
        }
    }
}
