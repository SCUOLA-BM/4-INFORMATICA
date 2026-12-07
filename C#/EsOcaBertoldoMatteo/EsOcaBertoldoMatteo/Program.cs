using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    internal class Program
    {
        public CTabellone Tabellone;
        public bool Fine;
        public static void Main(string[] args)
        {
            Program p = new Program();
            int n = 0;
            //scelta del numero di giocatori: 2, 3 o più
            while (n < 2 || n > 6)
            {
                Console.Write("Numero di giocatori (2-6): ");
                int.TryParse(Console.ReadLine(), out n);
            }
            p.Tabellone = new CTabellone(n);
            p.IniziaGioco();
        }

        public void IniziaGioco()
        {
            Fine = false;
            IscriviAdEventi();
            while (!Fine)
            {
                Console.WriteLine(Tabellone.Muovi());
                if(Tabellone.msg != "")
                {
                    Console.WriteLine(Tabellone.msg);
                    Tabellone.msg = "";
                }
                Console.ReadLine();
            }
        }

        public void IscriviAdEventi()
        {
            for(int i = 0; i<Tabellone.Giocatori.Length; i++)
            {
                do
                {
                    Console.WriteLine("Inserisci nome: ");
                    Tabellone.Giocatori[i].Nome = Console.ReadLine();
                } while (Tabellone.Giocatori[i].Nome == "");
                Tabellone.Giocatori[i].Fine += OnFine;
            }
        }

        public void OnFine(object sender, EventArgs e)
        {
            if(sender is CGiocatore gio)
            {
                //numero del giocatore nell'array degli iscritti, +1 perché si conta da 1
                int n = Array.IndexOf(Tabellone.Giocatori, gio) + 1;
                Console.WriteLine("HA VINTO IL GIOCATORE n° " + n + " (" + gio.Nome + ") in " + gio.Turni + " turni");
            }
            Fine = true;
        }
    }
}
