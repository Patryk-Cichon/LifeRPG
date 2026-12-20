using System.Windows;
using LifeRPG;

namespace LifeRPG.Wpf;

public partial class MainWindow : Window
{
    private Statystyki _statystyki;

    public MainWindow()
    {
        InitializeComponent();
        AktywnosciPlusyList.ItemsSource = Aktywnosc.Domyslne;
        _statystyki = MenedzerZapisu.Wczytaj() ?? new Statystyki();
        LstNagrody.ItemsSource = Sklep.DomyslneNagrody;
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
        OdswiezObrazekBossa();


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
    private void DodajMinutyZPrzycisku(object sender, int minuty)
    {
        if (sender is not FrameworkElement { Tag: Aktywnosc aktywnosc })
            return;

        int przyrost = _statystyki.DodajPunktyZaAktywnosc(aktywnosc.NazwaStatystyki, minuty);
        MenedzerZapisu.Zapisz(_statystyki);
        OdswiezWidok();

        TxtAktywnoscKomunikat.Text = $"+{minuty} min ({aktywnosc.Nazwa}) -> {aktywnosc.NazwaStatystyki} +{przyrost}";
    }

    private void Plus10_Click(object sender, RoutedEventArgs e) => DodajMinutyZPrzycisku(sender, 10);
    private void Plus30_Click(object sender, RoutedEventArgs e) => DodajMinutyZPrzycisku(sender, 30);
    private void Plus60_Click(object sender, RoutedEventArgs e) => DodajMinutyZPrzycisku(sender, 60);
    private void OdswiezBossa()
    {
        var boss = Lochy.PobierzAktualnegoBossa(_statystyki);
        TxtBoss.Text = boss is null
            ? "Wszyscy bossowie pokonani!"
            : $"{boss.Nazwa} (HP: {boss.HP}, Atak: {boss.Atak}, Pancerz: {boss.Pancerz})";
    }
    private void BtnKup_Click(object sender, RoutedEventArgs e)
    {
        if (LstNagrody.SelectedItem is not NagrodaSklepu wybrana)
        {
            MessageBox.Show("Najpierw wybierz nagrodę z listy.", "Sklep IRL");
            return;
        }

        var wynik = Sklep.KupNagrode(_statystyki, wybrana);
        MessageBox.Show(wynik.Komunikat, "Sklep IRL");

        if (wynik.Sukces)
        {
            MenedzerZapisu.Zapisz(_statystyki);
            OdswiezWidok();
        }
    }
    private void BtnWalcz_Click(object sender, RoutedEventArgs e)
    {
        var wynik = Lochy.WalczZAktualnymBossem(_statystyki);

        LstWalka.Items.Clear();
        foreach (var wpis in wynik.DziennikWalki)
        {
            LstWalka.Items.Add(wpis);
        }

        LstWalka.Items.Add("");
        LstWalka.Items.Add(wynik.Podsumowanie);

        if (wynik.Wygrana)
        {
            MenedzerZapisu.Zapisz(_statystyki);
        }

        OdswiezWidok();
        OdswiezBossa();
    }
    private void OdswiezObrazekBossa()
    {
        int numerBossa = Math.Clamp(_statystyki.PokonaniBossowie + 1, 1, 6);
        string sciezka = $"pack://application:,,,/LifeRPG.Wpf;component/Assets/AssetsBoss/Boss_{numerBossa}.png";

        try
        {
            ImgBoss.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(sciezka));
        }
        catch
        {
            ImgBoss.Source = null;
        }
    }
}
