using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Security.Cryptography.X509Certificates;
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
            p.Tabellone = new CTabellone();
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
                Tabellone.Giocatori[i].Fine += OnFine; //CORREGGI
            }
        }

        public void OnFine(object sender, EventArgs e)
        {
            if(sender is CGiocatore gio)
            Console.WriteLine(gio.Nome + " Ha vinto in "+ gio.Turni+ " turni");
            Fine = true;
        }
    }
}
