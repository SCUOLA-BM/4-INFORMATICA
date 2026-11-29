using Avalonia.Collections;
using Avalonia.Controls.Documents;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;

namespace EsReGuardiePedoniBertoldoMatteo
{
    internal class CGestionale
    {
        public List<CPedone> Pedoni { get; set; }
        public List<CGuardia> Guardie { get; set; }
        public CRe Re { get; set; }
        public ObservableCollection<string> Output { get; set; }
        private CPedone ped;
        private CGuardia gua;
        private string[] contenuto, comandi, figure;
        public int NumComandi;
        private static int index;
        public int Index { get { return index; } }

        public event EventHandler Attacca;
        public event EventHandler? Fine;
        public event EventHandler<string>? Cattura;
        public event EventHandler? AggiornaPedoni;
        public event EventHandler? AggiornaGuardie;

        public CGestionale()
        {
            Reset();
        }

        public string[] LeggiFile()
        {
            Reset();
            File.WriteAllText("output.txt", "");
            string percorso = "file.txt";
            if (File.Exists(percorso))
            {
                contenuto = File.ReadAllLines(percorso);
                comandi = contenuto[3..]; //copia dal 4 elemento in poi
                figure = contenuto[2].Split(" ");
                foreach (string p in figure)
                {
                    ped = new CPedone(p);
                    IscriviEventi(ped);
                    Pedoni.Add(ped);
                    AggiornaPedoni?.Invoke(this, EventArgs.Empty);
                }
                figure = contenuto[1].Split(" ");
                foreach (string g in figure)
                {
                    gua = new CGuardia(g);
                    IscriviEventi(gua);
                    Guardie.Add(gua);
                    AggiornaGuardie?.Invoke(this, EventArgs.Empty);
                }
                Re = new CRe(contenuto[0]);
                IscriviEventi(Re);
                NumComandi = comandi.Length;
            }
            return comandi;
        }

        public void IscriviEventi(CFigura f)
        {
            Attacca += f.GestisciAttacco;
            if (!(f is CRe)) Cattura += f.GestisciCattura;
            f.Messaggio += OnMessaggio;
        }

        public void Reset()
        {
            index = 0;
            RimuoviEventi();
            comandi = new string[100];
            contenuto = new string[103];
            Pedoni = new List<CPedone>();
            Guardie = new List<CGuardia>();
            Output = new ObservableCollection<string>();
        }

        public void Passo()
        {
            string[] output = new string[100];
            string[] comando = comandi[index].Split(" ");
            
            if (comandi[index] == "Attacca Re")
            {
                Output.Clear();
                Output.Add("> Attacca Re");
                ScriviFile("\n> Attacca Re\n");
                Attacca?.Invoke(this, EventArgs.Empty);
                index++;
            }
            else if (comando[0] == "Cattura")
            {
                index++;
                CFigura f = TrovaFigura(comando[1]);
                if (f == null) return;
                EventoCattura(f, comandi[index]);
            }
            else if (comandi[index] == "End")
            {
                Output.Clear();
                Output.Add("> End" );
                ScriviFile("\n> End\n");
                Fine?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Output.Add("Comando non valido");
                ScriviFile("Comando non valido");
            }
        }

        public CFigura TrovaFigura(string nome)
        {
            foreach (var p in Pedoni) if (p.Nome == nome) return p;

            foreach (var g in Guardie) if(g.Nome == nome) return g;

            return null; //non trovato
        }

        public void RimuoviEventi()
        {
            if (Re != null)
            {
                foreach (CPedone p in Pedoni)
                {
                    Cattura?.Invoke(this, p.Nome);
                }
                foreach (CGuardia g in Guardie)
                {
                    Cattura?.Invoke(this, g.Nome);
                }
                Cattura?.Invoke(this, "RE");
            }

        }

        public void ScriviFile(string str)
        {
            string percorso = "output.txt";
            File.AppendAllText(percorso, str + "\n");
        }

        //EventHandler
        public void OnMessaggio(object? sender, string frase)
        {
            if (sender is CFigura f)
            {
                ScriviFile(frase);
                Output.Add(frase);
            }
        }

        public void EventoCattura(CFigura f, string m)
        {

            Output.Clear();
            Output.Add("> " + m);
            ScriviFile("\n> " + m + "\n");
            Cattura?.Invoke(this, f.Nome);
            if (f is CPedone ped)
            {
                Pedoni.Remove(ped);
                AggiornaPedoni?.Invoke(this, EventArgs.Empty);
            }
            else if (f is CGuardia gua)
            {
                Guardie.Remove(gua);
                AggiornaGuardie?.Invoke(this, EventArgs.Empty);
            }

        }
    }
}
