# FinanceTracker

Desktopová aplikace pro evidenci osobních příjmů a výdajů. Semestrální projekt na ČZU, C# a Windows Forms.

## Co umí

- přidání, úprava a smazání transakce (částka, datum, kategorie, poznámka), před smazáním se zeptá
- kontrola zadaných údajů
- filtrování podle roku, měsíce, typu, kategorie a rozsahu částky
- celkové příjmy, výdaje, zůstatek a koláčový graf výdajů (rozsah částky se do nich nepočítá)
- ukládání do souboru `transactions.json` a export do JSON
- záloha poškozeného datového souboru do `transactions.json.bak`

## Tabulka

- upravené šířky sloupců, které lze měnit myší
- pevná výška řádků a záhlaví
- čtvercové záhlaví řádků
- výběr celého řádku, hodnoty se upravují jen přes dialog

## Klávesové zkratky

| Zkratka | Akce |
|---|---|
| Ctrl+N | nová transakce |
| Ctrl+E | export do JSON |
| Ctrl+R | resetování filtrů |
| Alt+F4 | ukončení aplikace |

## Spuštění

Potřeba je Windows a .NET 10 SDK nebo Visual Studio. Otevřete `FinanceTracker.slnx` a stiskněte F5.

Ukázková data: soubor `transactions.json` z kořene repozitáře zkopírujte do `bin/Debug/net10.0-windows` a aplikaci spusťte.

## Struktura

- `Models` – transakce a seznam kategorií
- `Services` – práce s daty a výpočet souhrnů
- `HomePageForm` – hlavní okno
- `TransactionDialog` – okno pro přidání a úpravu
- `SummaryCard` – vlastní komponenta pro souhrnné údaje