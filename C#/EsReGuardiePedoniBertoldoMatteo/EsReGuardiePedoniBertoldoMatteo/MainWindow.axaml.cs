using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace EsReGuardiePedoniBertoldoMatteo;

public partial class MainWindow : Window
{
    string[] comandi;
    CGestionale g;
    public MainWindow()
    {
        InitializeComponent();
        comandi = new string[100];
        g = new CGestionale();
        g.Fine += OnFine;
        g.Attacca += OnColori;
    }

    public void OnColori(object sender, EventArgs e)
    {
        Re.Background = Brushes.Red;
        Guardie.Background = Brushes.LightBlue;
        Pedoni.Background = Brushes.Yellow;
    }

    public new void OnFine(object sender, EventArgs e)
    {
        Prossimo.IsEnabled = false;
        EseguiTutto.IsEnabled = false;
        g.Output.Add("Simulazione Terminata");
        g.ScriviFile("Simulazione terminata");
    }

    private void CaricaFile(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ListaFileInput.ItemsSource = g.LeggiFile();
        Prossimo.IsEnabled = true;
        EseguiTutto.IsEnabled = true;
        CaricaFigure();
    }

    public void CaricaFigure()
    {
        Pedoni.ItemsSource = g.PedoniString;
        Guardie.ItemsSource = g.GuardieString;
        ListaFileOutput.ItemsSource = g.Output;
        Re.Content = "♔" + g.Re.Nome;
    }

    private async void Passo(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        g.Passo();
        Prossimo.IsEnabled = false;
        EseguiTutto.IsEnabled = false;
        await Task.Delay(1000);
        Prossimo.IsEnabled = true;
        EseguiTutto.IsEnabled = true;

        Re.Background = Brushes.Black;
        Guardie.Background = Brushes.Black;
        Pedoni.Background = Brushes.Black;
        ListaFileInput.SelectedIndex = g.Index;


    }

    private async void eseguiTutto(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        EseguiTutto.IsEnabled = false;
        Prossimo.IsEnabled = false;
        for(int i = 0; i< g.NumComandi; i++ )
        {
            Passo(sender, e);
            await Task.Delay(2000);
        }
    }
}