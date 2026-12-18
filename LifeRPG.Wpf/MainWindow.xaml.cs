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
    private void OdswiezBossa()
    {
        var boss = Lochy.PobierzAktualnegoBossa(_statystyki);
        TxtBoss.Text = boss is null
            ? "Wszyscy bossowie pokonani!"
            : $"{boss.Nazwa} (HP: {boss.HP}, Atak: {boss.Atak}, Pancerz: {boss.Pancerz})";
    }

    private void BtnWalcz_Click(object sender, RoutedEventArgs e)
    {
        var wynik = Lochy.WalczZAktualnymBossem(_statystyki);
        TxtBoss.Text = wynik.Podsumowanie;

        if (wynik.Wygrana)
        {
            MenedzerZapisu.Zapisz(_statystyki); // dopasuj do swojej nazwy metody zapisu
        }

        OdswiezWidok();
        OdswiezBossa();
    }

    private void BtnKup_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Sklep zostanie podpięty po przeniesieniu Sklep.cs do Core.");
    }
}