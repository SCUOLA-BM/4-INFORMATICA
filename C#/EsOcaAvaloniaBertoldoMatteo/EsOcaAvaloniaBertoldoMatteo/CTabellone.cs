using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    internal class CTabellone
    {
        public CCasella[] Caselle { get; set; }
        public List<CGiocatore> Giocatori { get; set; }
        private int Turno;
        public CGiocatore g { get; set; }
        // chi deve giocare adesso: Muovi() avanza già il turno quando inizia, quindi
        // dopo una mossa indica sempre il prossimo giocatore
        public CGiocatore Attuale { get { return Giocatori[Turno]; } }
        public int NumGiocatori { get; private set; }
        public event EventHandler<string> Messaggio;
        private readonly List<string> messaggi = new List<string>();   // messaggi del turno in attesa della fine dell'animazione

        public CTabellone()
        {
            Turno = 0;
            Caselle = new CCasella[64];
            InizializzaCaselle();
            Giocatori = new List<CGiocatore>();
            Tabellone();
            NumGiocatori = 0;
        }

        

        public void InizializzaCaselle()
        {
            for (int i = 0; i < 64; i++)
            {
                Caselle[i] = new CCasella(i);   // CORREZIONE: numero passato al costruttore (prima era un contatore static)
            }
        }

        public void Tabellone()
        {
            foreach (CCasella c in Caselle)
            {
                if (c.Numero == 5 || c.Numero == 9 || c.Numero == 18 || c.Numero == 27 || c.Numero == 36 || c.Numero == 45 || c.Numero == 54)
                {
                    c.Text += "\n🦢";
                    c.Tipo = ETipoCasella.Oca;
                    c.Evento += OnOca;
                }
                else if (c.Numero == 6)
                {
                    c.Text += "\n🌉";
                    c.Tipo = ETipoCasella.Ponte;
                    c.Evento += OnPonte;
                }
                else if (c.Numero == 19)
                {
                    c.Text += "\nCasa";
                    c.Tipo = ETipoCasella.Casa;
                    c.Evento += OnCasa;
                }
                else if (c.Numero == 31)
                {
                    c.Text += "\n⛓️";
                    c.Tipo = ETipoCasella.Prigione;
                    c.Evento += OnPrigione;
                }
                else if (c.Numero == 42)
                {
                    c.Text += "\n🌀";
                    c.Tipo = ETipoCasella.Labirinto;
                    c.Evento += OnLabirinto;
                }
                else if (c.Numero == 58)
                {
                    c.Text += "\n💀";
                    c.Tipo = ETipoCasella.Scheletro;
                    c.Evento += OnScheletro;
                }
                else if (c.Numero == 63)
                {
                    c.Text += "\n🏆";
                }else
                c.Tipo = ETipoCasella.Normale;
            }
        }
        public void Muovi()
        {
            if (NumGiocatori == 0) return;

            g = Giocatori[Turno];
            Turno = (Turno + 1) % NumGiocatori;

            if (g.Casa > 0)
            {
                g.Casa--;
                Msg(g.Nome + " deve restare ancora " + g.Casa + " turni in Casa");
                MostraMessaggi();
                return;
            }

            if (g.Prigione)
            {
                Msg(g.Nome + " è in prigione e salta il turno");
                MostraMessaggi();
                return;
            }

            int casella = g.Tira(-1);

            Msg(g.Nome + " spostato in casella (" + casella + ") con lancio di " + g.Dadi);

            ScontroConAltri();
            Caselle[casella].Turno();
        }

        private void Msg(string testo)
        {
            messaggi.Add(testo);
        }

        public void MostraMessaggi()
        {
            foreach (string m in messaggi)
            {
                Messaggio?.Invoke(this, m);
            }
            messaggi.Clear();
        }
        private void ScontroConAltri()
        {
            if (g.Posizione <= 0 || g.Posizione == 31) return;

            foreach (CGiocatore altro in Giocatori)
            {
                if (altro != g && altro.Posizione == g.Posizione)
                {
                    altro.Posizione = 0;
                    altro.Casa = 0;
                    altro.Prigione = false;
                    Msg(altro.Nome + " torna alla partenza: " + g.Nome + " è arrivato sulla sua casella!");
                }
            }
        }

        public void AddGiocatore(string n, IBrush colore)
        {
            g = new CGiocatore(n, colore);
            Giocatori.Add(g);
            NumGiocatori++;
        }



        public void OnOca(object sender, EventArgs e)
        {
            string msg = g.Nome + " è finito nella casella Oca (" + g.Posizione + ")";
            int tiro = g.Tira(g.Dadi); 
            Msg(msg + " ed è saltato alla casella " + g.Posizione);
            ScontroConAltri();
            Caselle[tiro].Turno();
        }

        public void OnPonte(object sender, EventArgs e)
        {
            
            int casella = g.Tira(g.Dadi);
            Msg(g.Nome + " è finito nella casella Ponte (6): ripete il movimento ed è saltato alla casella " + casella);
            ScontroConAltri();
            Caselle[casella].Turno();
        }

        public void OnCasa(object sender, EventArgs e)
        {
            g.Casa = 3;
            Msg(g.Nome + " è finito nella casella Casa (19) e ci rimarrà per 3 turni");
        }

        public void OnPrigione(object sender, EventArgs e)
        {
            foreach (CGiocatore gio in Giocatori)
            {
                gio.Prigione = false;
            }
            g.Prigione = true;

            Msg(g.Nome + " è finito nella casella Prigione (31) e ci rimarrà fino a quando un altro giocatore non ci finisce");
        }

        public void OnLabirinto(object sender, EventArgs e)
        {
            g.Posizione = 39;
            ScontroConAltri();  
            Caselle[g.Posizione].Turno();
            Msg(g.Nome + " è finito nella casella Labirinto (42) ed è tornato alla casella " + g.Posizione);
        }

        public void OnScheletro(object sender, EventArgs e)
        {
            g.Posizione = 1;
            ScontroConAltri();
            Caselle[g.Posizione].Turno();
            Msg(g.Nome + " è finito nella casella Scheletro (58) ed è tornato alla casella " + g.Posizione);
        }

    }
}
