using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using LifeRPG;

namespace LifeRPG.Wpf;



public partial class MainWindow : Window
{
    private Statystyki _statystyki;
    private bool _oczekujeNaKolejnegoBossa;
    private WynikWalki? _ostatniWynikWalki;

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
        OdswiezStatystyki();
        var aktualnyBoss = Lochy.PobierzAktualnegoBossa(_statystyki);
        OdswiezPanelBossa(aktualnyBoss, aktualnyBoss == null);
        OdswiezHpGracza();
    }
    private void OdswiezPanelBossa(Boss? boss, bool wszyscyPokonani)
    {
        if (boss == null)
        {
            TxtBoss.Text = wszyscyPokonani ? "Wszyscy bossowie pokonani!" : "Brak bossa";
            ImgBoss.Source = null;
            PbBossHp.Maximum = 100;
            PbBossHp.Value = 0;
            TxtBossHp.Text = wszyscyPokonani ? "0 / 0" : "—";
            return;
        }

        TxtBoss.Text = $"{boss.Nazwa} (HP: {boss.MaxHP}, Atak: {boss.Atak}, Pancerz: {boss.Pancerz})";

        int indeks = -1;
        for (int i = 0; i < Lochy.DomyslniBossowie.Count; i++)
        {
            if (Lochy.DomyslniBossowie[i].Nazwa == boss.Nazwa)
            {
                indeks = i;
                break;
            }
        }

        int numerBossa = indeks >= 0
            ? Math.Clamp(indeks + 1, 1, 6)
            : Math.Clamp(_statystyki.PokonaniBossowie + 1, 1, 6);

        string sciezka = $"pack://application:,,,/LifeRPG.Wpf;component/Assets/AssetsBoss/Boss_{numerBossa}.png";
        try
        {
            ImgBoss.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(sciezka));
        }
        catch
        {
            ImgBoss.Source = null;
        }

        int hp = Math.Clamp(boss.HP, 0, boss.MaxHP);
        PbBossHp.Maximum = boss.MaxHP;
        PbBossHp.Value = hp;
        TxtBossHp.Text = $"{hp} / {boss.MaxHP}";
    }
    private void OdswiezStatystyki()
    {
        TxtStatystyki.Text =
            $"Poziom: {_statystyki.Poziom}\n" +
            $"Złoto: {_statystyki.Zloto}\n" +
            $"Sprawność: {_statystyki.Sprawność}\n" +
            $"Inteligencja: {_statystyki.Inteligencja}\n" +
            $"Wiedza: {_statystyki.Wiedza}\n" +
            $"Dyscyplina: {_statystyki.Dyscyplina}";
        Title = $"LifeRPG v1.0— Poziom {_statystyki.Poziom} | {_statystyki.Zloto} zł";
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
        if (_oczekujeNaKolejnegoBossa)
        {
            _oczekujeNaKolejnegoBossa = false;
            _ostatniWynikWalki = null;
            BtnWalcz.Content = "Walcz z bossem";
            LstWalka.Items.Clear();
            OdswiezWidok();
            return;
        }

        var wynik = Lochy.WalczZAktualnymBossem(_statystyki);
        _ostatniWynikWalki = wynik;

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
        OdswiezStatystyki();
        int? hpPoWalce = PobierzOstatnieHpGracza(wynik.DziennikWalki);
        OdswiezHpGracza(hpPoWalce);
        OdswiezPanelBossa(wynik.Boss, wynik.WszyscyPokonani);

        if (wynik.Wygrana && !wynik.WszyscyPokonani)
        {
            _oczekujeNaKolejnegoBossa = true;
            BtnWalcz.Content = "Następny boss";
        }
        else if (wynik.WszyscyPokonani)
        {
            _oczekujeNaKolejnegoBossa = false;
            BtnWalcz.Content = "Wszyscy pokonani";
            BtnWalcz.IsEnabled = false;
        }
        else
        {
            _oczekujeNaKolejnegoBossa = false;
            BtnWalcz.Content = "Walcz z bossem";
        }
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
    private void OdswiezBossa(Boss? boss)
    {
        if (boss == null || boss.MaxHP <= 0)
        {
            PbBossHp.Maximum = 100;
            PbBossHp.Value = 0;
            TxtBossHp.Text = "Pokonani";
            return;
        }

        int hp = Math.Clamp(boss.HP, 0, boss.MaxHP);
        PbBossHp.Maximum = boss.MaxHP;
        PbBossHp.Value = hp;
        TxtBossHp.Text = $"{hp} / {boss.MaxHP}";
    }
    private void OdswiezHpGracza(int? aktualneHp = null)
    {
        int maxHp = Math.Max(1, _statystyki.MaxHP);
        int hp = Math.Clamp(aktualneHp ?? maxHp, 0, maxHp);

        PbGraczHp.Maximum = maxHp;
        PbGraczHp.Value = hp;
        TxtGraczHp.Text = $"{hp} / {maxHp}";
    }
    private static int? PobierzOstatnieHpGracza(IReadOnlyList<string> dziennik)
    {
        for (int i = dziennik.Count - 1; i >= 0; i--)
        {
            const string marker = "Twoje HP: ";
            int idx = dziennik[i].IndexOf(marker, StringComparison.Ordinal);
            if (idx >= 0)
            {
                string liczba = dziennik[i][(idx + marker.Length)..].TrimEnd('.');
                if (int.TryParse(liczba, out int hp))
                    return hp;
            }
        }
        return null;
    }
private void LstNagrody_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    int index = LstNagrody.SelectedIndex;
    if (index < 0)
    {
        ImgNagroda.Source = null;
        return;
    }

    ImgNagroda.Source = WczytajObrazNagrody(index);
}
    private static BitmapImage? WczytajObrazNagrody(int index)
    {
        int numer = index + 1;
        string[] rozszerzenia = ["jpg", "jpeg", "png"];

        foreach (string ext in rozszerzenia)
        {
            string uri = $"pack://application:,,,/Assets/AssetsNagrody/Nagroda_{numer}.{ext}";
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(uri, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Nagroda] {uri} -> {ex.GetType().Name}: {ex.Message}");
            }
        }

        return null;
    }
    private void SklepTab_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && BtnKup.IsEnabled && LstNagrody.SelectedItem != null)
        {
            BtnKup_Click(BtnKup, new RoutedEventArgs());
            e.Handled = true;
        }
    }

    private void LochyTab_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && BtnWalcz.IsEnabled)
        {
            BtnWalcz_Click(BtnWalcz, new RoutedEventArgs());
            e.Handled = true;
        }
    }
}
