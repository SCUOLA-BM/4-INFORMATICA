using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    internal class CTabellone
    {
        public CCasella[] Caselle;
        public CGiocatore[] Giocatori;
        public int Turno;
        public string msg;
        CGiocatore g;
        public const int NumGiocatori = 2; //SELEZIONA NUMERO GIOCATORI

        public CTabellone()
        {
            Turno = 0;
            Caselle = new CCasella[64];
            InizializzaCaselle();
            Giocatori = new CGiocatore[NumGiocatori];
            InizializzaGiocatori();
            g = new CGiocatore("esempio");
            Tabellone();
            msg = "";
        }

        public void InizializzaGiocatori()
        {
            for (int i = 0; i < NumGiocatori; i++)
            {
                Giocatori[i] = new CGiocatore("");
            }
        }

        public void InizializzaCaselle()
        {
            for(int i = 0; i<64; i++)
            {
                Caselle[i] = new CCasella();
            }
        }

        public void Tabellone()
        {
            foreach(CCasella c in Caselle)
            {
                if (c.Numero == 5 || c.Numero == 9 || c.Numero == 18 || c.Numero == 27 || c.Numero == 36 || c.Numero == 45 || c.Numero == 54)
                {
                    c.Tipo = ETipoCasella.Oca;
                    c.Evento += OnOca;
                }
                else if (c.Numero == 6)
                {
                    c.Tipo = ETipoCasella.Ponte;
                    c.Evento += OnPonte;
                }
                else if (c.Numero == 19)
                {
                    c.Tipo = ETipoCasella.Casa;
                    c.Evento += OnCasa;
                }
                else if (c.Numero == 31)
                {
                    c.Tipo = ETipoCasella.Prigione;
                    c.Evento += OnPonte;
                }
                else if (c.Numero == 42)
                {
                    c.Tipo = ETipoCasella.Labirinto;
                    c.Evento += OnLabirinto;
                }
                else if (c.Numero == 58)
                {
                    c.Tipo = ETipoCasella.Scheletro;
                    c.Evento += OnScheletro;
                }
                c.Tipo = null;
            }
        }
        public string Muovi()
        {
            g = Giocatori[Turno];
            Turno++;
            if (Turno == NumGiocatori) Turno = 0;
            if (g.Casa > 0)
            {
                g.Tira(null);
                return "\n"+g.Nome + "deve restare per ancora "+g.Casa+" turni in Casa";
            }
            Caselle[g.Tira(null)].Turno();
            return "\n" + g.Nome + " spostato in casella (" + g.Posizione + ") con lancio di "+ g.Dadi;
        }

        public void OnOca(object sender, EventArgs e)
        {
            if(sender is CCasella c)
            {
                msg += "\n" + g.Nome + " è finito nella casella Oca (" + g.Posizione + ")";
                int tiro = g.Tira(g.Dadi);
                msg += " ed è saltato alla casella " + 
                g.Posizione;
                Caselle[tiro].Turno();
            }
        }

        public void OnPonte(object sender, EventArgs e)
        {
            if (sender is CCasella c)
            {
                g.Posizione = 12;
                Caselle[g.Posizione].Turno();
            }
            msg += "\n" + g.Nome + " è finito nella casella Ponte (6) ed è saltato alla casella " + g.Posizione;
        }

        public void OnCasa(object sender, EventArgs e)
        {
            if (sender is CCasella c)
            {
                g.Casa = 3;
            }
            msg += "\n" + g.Nome + " è finito nella casella Casa (19) e ci rimarrà per 3 turni";
        }

        public void OnPrigione(object sender, EventArgs e)
        {
            if (sender is CCasella c)
            {
                foreach(CGiocatore gio in Giocatori)
                {
                    gio.Prigione = false;
                }
                g.Prigione = true;
                msg += "\n" + g.Nome + " è finito nella casella Prigione (31) e ci rimarrà fino a quando un altro giocatore non ci finisce";
            }
        }

        public void OnLabirinto(object sender, EventArgs e)
        {
            if (sender is CCasella c)
            {
                g.Posizione = 39;
                Caselle[g.Posizione].Turno();
                msg += "\n" + g.Nome + " è finito nella casella Labirinto (42) ed è tornato alla casella " + g.Posizione;
            }
        }

        public void OnScheletro(object sender, EventArgs e)
        {
            if (sender is CCasella c)
            {
                g.Posizione = 1;
                Caselle[g.Posizione].Turno();
                msg += "\n" + g.Nome + " è finito nella casella Scheletro (58) ed è tornato alla casella " + g.Posizione;
            }
        }

    }
}
