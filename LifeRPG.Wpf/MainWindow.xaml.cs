using System.Windows;
using LifeRPG;

namespace LifeRPG.Wpf;

public partial class MainWindow : Window
{
    private Statystyki _statystyki;

    public MainWindow()
    {
        InitializeComponent();
        _statystyki = MenedzerZapisu.Wczytaj() ?? new Statystyki();
        OdswiezWidok();
    }

    private void OdswiezWidok()
    {
        TxtStatystyki.Text =
            $"Poziom: {_statystyki.Poziom}\n" +
            $"Złoto: {_statystyki.Zloto}\n" +
            $"Sprawność: {_statystyki.Sprawność}\n" +
            $"Inteligencja: {_statystyki.Inteligencja}\n" +
            $"Wiedza: {_statystyki.Wiedza}\n" +
            $"Dyscyplina: {_statystyki.Dyscyplina}";

        TxtBoss.Text = "Lochy wkrótce (przenieś Lochy.cs do Core)";
        LstNagrody.ItemsSource = null;
    }

    private void BtnZapisz_Click(object sender, RoutedEventArgs e)
    {
        MenedzerZapisu.Zapisz(_statystyki);
        LstWalka.Items.Add("Zapisano postęp.");
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        _statystyki = new Statystyki();
        MenedzerZapisu.Zapisz(_statystyki);
        LstWalka.Items.Clear();
        LstWalka.Items.Add("Zresetowano postać.");
        OdswiezWidok();
    }

    private void BtnWalcz_Click(object sender, RoutedEventArgs e)
    {
        LstWalka.Items.Add("Walka zostanie podpięta po przeniesieniu Lochy.cs do Core.");
    }

    private void BtnKup_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Sklep zostanie podpięty po przeniesieniu Sklep.cs do Core.");
    }
}