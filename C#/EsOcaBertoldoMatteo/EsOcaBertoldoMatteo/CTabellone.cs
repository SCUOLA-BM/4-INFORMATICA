using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsOcaBertoldoMatteo
{
    internal class CTabellone
    {
        public CCasella[] Caselle;
        public CGiocatore[] Giocatori;
        public int Turno;
        public string msg { get; set; }
        CGiocatore g;
        public int NumGiocatori; //scelto dall'utente all'avvio (prima era una costante = 3)

        public CTabellone(int numGiocatori)
        {
            NumGiocatori = numGiocatori; //il valore arriva da Program.Main
            Turno = 0;
            Caselle = new CCasella[64];
            InizializzaCaselle();
            Giocatori = new CGiocatore[NumGiocatori];
            InizializzaGiocatori();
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
                Caselle[i] = new CCasella(i);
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
                    c.Evento += OnPrigione;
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
            }
        }
        public string Muovi()
        {
            g = Giocatori[Turno];
            Turno++;
            Turno = Turno % NumGiocatori;

            if (g.Casa > 0)
            {
                //i turni di attesa si scalano qui e non in Tira, così il conteggio mostrato è giusto
                string s = "\n" + g.Nome + " deve restare ancora " + g.Casa + " turni in Casa";
                g.Casa--;
                return s;
            }
            if (g.Prigione)
            {
                //chi è in Prigione salta il turno: senza questo controllo si ritriggerava la casella 31 a ogni giro
                return "\n" + g.Nome + " è in Prigione (31) e aspetta che un altro giocatore ci finisca";
            }

            Caselle[g.Tira(null)].Turno();

            //SE ARRIVA SULLA CASELLA DI UN ALTRO GIOCATORE, LO MANDA ALLA PARTENZA
            //controllo fatto dopo gli effetti della casella, così vale anche per la posizione finale dopo Oca/Ponte/Labirinto/Scheletro
            foreach (CGiocatore altro in Giocatori)
            {
                if (altro != g && altro.Posizione == g.Posizione && g.Posizione > 0)
                {
                    altro.Posizione = 0;
                    msg += "\n" + altro.Nome + " era sulla casella " + g.Posizione + " e torna alla partenza";
                }
            }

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
            //"si ripete il movimento": si riusa lo stesso tiro di dadi (prima si saltava sempre alla casella 12)
            msg += "\n" + g.Nome + " è finito nella casella Ponte (6) e ripete il movimento";
            Caselle[g.Tira(g.Dadi)].Turno();
            msg += " fino alla casella " + g.Posizione;
        }

        public void OnCasa(object sender, EventArgs e)
        {
            g.Casa = 3;
            msg += "\n" + g.Nome + " è finito nella casella Casa (19) e ci rimarrà per 3 turni";
        }

        public void OnPrigione(object sender, EventArgs e)
        {
            foreach(CGiocatore gio in Giocatori)
            {
                gio.Prigione = false;
            }
            g.Prigione = true;
            msg += "\n" + g.Nome + " è finito nella casella Prigione (31) e ci rimarrà fino a quando un altro giocatore non ci finisce";
        }

        public void OnLabirinto(object sender, EventArgs e)
        {
            g.Posizione = 39;
            msg += "\n" + g.Nome + " è finito nella casella Labirinto (42) ed è tornato alla casella " + g.Posizione;
            Caselle[g.Posizione].Turno();
        }

        public void OnScheletro(object sender, EventArgs e)
        {
            g.Posizione = 1;
            msg += "\n" + g.Nome + " è finito nella casella Scheletro (58) ed è tornato alla casella " + g.Posizione;
            Caselle[g.Posizione].Turno();
        }

    }
}
