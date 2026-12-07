using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Media;
using EsOcaBertoldoMatteo;
using System;
using System.Threading.Tasks;

namespace EsOcaAvaloniaBertoldoMatteo;

public partial class MainWindow : Window
{
    CTabellone Tabellone;
    Border[] Caselle;
    int[] Posizioni;
    string[] facce = { "1️⃣", "2️⃣", "3️⃣", "4️⃣", "5️⃣", "6️⃣", "7️⃣", "8️⃣", "9️⃣", "🔟", "1️⃣1️⃣", "1️⃣2️⃣" };
    Random rand = new Random();  

    public MainWindow()
    {
        InitializeComponent();
        Reset();
    }

    public void IscriviEvento()
    {
        Tabellone.Messaggio += OnMessaggio;
        foreach (CGiocatore g in Tabellone.Giocatori)
        {
            g.AggiornaPos += OnAggiornaPos;
            g.Fine += OnFine;
        }
    }

    public void OnMessaggio(object? sender, string msg)
    {
        ListRisultati.Items.Add(msg);
        ListRisultati.ScrollIntoView(ListRisultati.ItemCount - 1);
    }

    public void OrdinePosizioni() //La nuova posizione che avrebbe dovuto occupare per costruire la tabella
    {
        Posizioni = new int[] {
            0 , 1 , 2 , 3 , 4 , 5 , 6 , 7 , 8 ,
            17, 26, 35, 44, 53, 62, 61, 60, 59,
            58, 57, 56, 55, 54, 45, 36, 27, 18,
            9 , 10, 11, 12, 13, 14, 15, 16, 25,
            34, 43, 52, 51, 50, 49, 48, 47, 46,
            37, 28, 19, 20, 21, 22, 23, 24, 33,
            42, 41, 40, 39, 38, 29, 30, 31, 32
};
    }

    public void CreaTabellone() //ordinato le caselle in array TextBlocks
    {
        GridTabellone.Children.Clear();

        int indiceGriglia;
        foreach (CCasella c in Tabellone.Caselle)
        {
            if (c.Numero == 0) continue;
            Border casella = new Border
            {
                Background = Brushes.ForestGreen,
                BorderBrush = Brushes.SaddleBrown,
                BorderThickness = new Avalonia.Thickness(2),
                CornerRadius = new Avalonia.CornerRadius(6),
                Margin = new Avalonia.Thickness(2),
                Child = new TextBlock
                {
                    Text = c.Text,
                    FontSize = 16,
                    Foreground = Brushes.White,

                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                }

            };

            indiceGriglia = Posizioni[c.Numero - 1];
            Caselle[indiceGriglia] = casella;
        }
        int rig;
        int col;
        for (int i = 0; i < Caselle.Length; i++)
        {
            if (Caselle[i] == null) continue;

            rig = i / 9;
            col = i % 9;

            Grid.SetColumn(Caselle[i], col);
            Grid.SetRow(Caselle[i], rig);

            GridTabellone.Children.Add(Caselle[i]);
        }


    }

    public async void OnAggiornaPos(object? sender, EventArgs e)
    {
        if (sender is CGiocatore gio)
        {
            await AnimazioneDado(gio.Dadi);

            Tabellone.MostraMessaggi();

            foreach (var casella in Caselle)
            {
                casella.BorderBrush = Brushes.SaddleBrown;
                casella.Background = Brushes.ForestGreen;
            }

            foreach (CGiocatore g in Tabellone.Giocatori)
            {
                if (g.Posizione <= 0) continue;

                Border c = Caselle[Posizioni[g.Posizione - 1]];

                if (c.Background == Brushes.ForestGreen) c.Background = g.Colore;
                else c.BorderBrush = g.Colore;                                      
            }
        }

    }

    public void OnFine(object? sender, EventArgs e)
    {
        Play.IsVisible = false;
        End.IsVisible = true;

        int numero = Tabellone.Giocatori.IndexOf(Tabellone.g) + 1;
        string testo = "HA VINTO IL GIOCATORE n° " + numero + " (" + Tabellone.g.Nome + ")";

        TxtVincitore.Text = testo + " in " + Tabellone.g.Turni + " turni";
        ListRisultati.Items.Add(testo);
    }

    public async Task AnimazioneDado(int n)
    {
        if (n < 1 || n > 12) return;

        BtnDado.IsEnabled = false;
        TxtValoreDado.FontSize = 26;

        for (int i = 0; i < 6; i++)
        {
            TxtValoreDado.Text = facce[rand.Next(0, 12)];
            await Task.Delay(500);
        }

        TxtValoreDado.Text = facce[n - 1];
        BtnDado.IsEnabled = true;
    }
    private void BtnDado_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Tabellone.Muovi();
        AggiornaTurno();
    }

    private void AggiornaTurno()
    {
        TxtTurno.Text = "Turno: " + Tabellone.Attuale.Nome;
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (TxtNomeGio.Text == null || TxtNomeGio.Text == "")
        {
            Output.Text = "Inserisci Nome";
            return;
        }
        IBrush coloreScelto = new SolidColorBrush(PickerColor.Color);
        Tabellone.AddGiocatore(TxtNomeGio.Text, coloreScelto);
        Output.Text = TxtNomeGio.Text + " aggiunto con successo!";
        TxtNomeGio.Text = "";
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (Tabellone.NumGiocatori < 2)
        {
            Output.Text = "Servono almeno 2 giocatori!";
            return;
        }

        Setting.IsVisible = false;
        Play.IsVisible = true;
        IscriviEvento();
        AggiornaTurno();
    }

    private void BtnRigioca_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Setting.IsVisible = true;
        End.IsVisible = false;
        Reset();
    }

    public void Reset()
    {
        Tabellone = new CTabellone();
        Caselle = new Border[63];
        OrdinePosizioni();
        CreaTabellone();
        ListRisultati.Items.Clear(); 
    }
}