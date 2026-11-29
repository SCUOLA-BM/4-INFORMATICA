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
        public ObservableCollection<string> PedoniString { get; set; }
        public List<CGuardia> Guardie { get; set; }
        public ObservableCollection<string> GuardieString { get; set; }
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
                    IscriviEventi(ped); ;
                    Pedoni.Add(ped);
                    PedoniString.Add("♟️ " + p);
                }
                figure = contenuto[1].Split(" ");
                foreach (string g in figure)
                {
                    gua = new CGuardia(g);
                    IscriviEventi(gua);
                    Guardie.Add(gua);
                    GuardieString.Add("♖ " + g);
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
            PedoniString = new ObservableCollection<string>();
            GuardieString = new ObservableCollection<string>();
            Output = new ObservableCollection<string>();
        }

        public void Passo()
        {
            string[] output = new string[100];
            string[] comando = comandi[index].Split(" ");
            Output.Clear();
            Output.Add("> " + comandi[index]);
            ScriviFile("\n> " + comandi[index] + "\n");
            if (comandi[index] == "Attacca Re")
            {
                Attacca?.Invoke(this, EventArgs.Empty);
                index++;
            }
            else if (comando[0] == "Cattura")
            {
                index++;
                Cattura?.Invoke(this, comando[1]); //per sottoscriverlo
                foreach (CPedone p in Pedoni)
                {
                    if (p.Nome == comando[1])
                    {
                        Pedoni.Remove(p);
                        AggiornaPedoniString();
                        return;
                    }
                }
                foreach (CGuardia g in Guardie)
                {
                    if (g.Nome == comando[1])
                    {
                        Guardie.Remove(g);
                        AggiornaGuardieString();
                        return;
                    }
                }
            }
            else if (comandi[index] == "End")
            {
                Fine?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Output.Add("Comando non valido");
                ScriviFile("Comando non valido");
            }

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

        public void AggiornaPedoniString()
        {
            PedoniString.Clear();
            foreach (CPedone p in Pedoni)
            {
                PedoniString.Add("♟️ " + p.Nome);
            }
        }

        public void AggiornaGuardieString()
        {
            GuardieString.Clear();
            foreach (CGuardia g in Guardie)
            {
                GuardieString.Add("♖ " + g.Nome);
            }
        }

        public virtual void ScatenaEvento(EventHandler<string>? evento)
        {
            if (evento == null) return;
            Output.Clear();
            Output.Add("> " + comandi[index]);
            ScriviFile("\n> " + comandi[index] + "\n");
            evento?.Invoke(this, comandi[index]); //scateno evento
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
    }
}
