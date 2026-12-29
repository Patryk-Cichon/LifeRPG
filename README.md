# LifeRPG

Desktopowa aplikacja do gamifikacji codziennych nawyków w stylu RPG, napisana w C# (.NET 10, WPF) z wydzieloną warstwą logiki domenowej.

## Struktura projektu
- `LifeRPG.Core` – logika gry, statystyki postaci, system lochów i zarządzanie zapisem.
- `LifeRPG.Wpf` – interfejs desktopowy (WPF): karta postaci, aktywności, sklep IRL, lochy.
- `LifeRPG` – wersja konsolowa projektu.

## Funkcjonalności
- **Karta postaci:** poziom, złoto, atrybuty oraz dynamiczny pasek HP.
- **Lochy:** turowe walki z 6 bossami, portrety przeciwników, nagrody w złocie i płynne przechodzenie między walkami (z obsługą klawisza `Enter`).
- **Sklep IRL:** lista nagród z podglądem grafik i szybkim zakupem (`Enter`).
- **Zapis stanu:** trwałe zapisywanie postępów postaci oraz możliwość resetu.

## Zasoby graficzne
Grafiki znajdują się w `LifeRPG.Wpf/Assets/` (jako WPF `Resource`):
- `tlo.png` – tło aplikacji
- `AssetsBoss/Boss_1.png`–`Boss_6.png` – portrety bossów
- `AssetsNagrody/Nagroda_1.jpg`–`Nagroda_3.jpg` – podgląd nagród w sklepie

## Uruchomienie
1. Otwórz plik `LifeRPG.slnx` w Visual Studio.
2. Ustaw projekt startowy na `LifeRPG.Wpf`.
3. Zbuduj i uruchom (`F5`).