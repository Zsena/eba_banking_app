# EBA – Egyszerű Banki Alkalmazás
WPF / C# beadandó projekt (MVVM)

## 1. Projekt áttekintése
Az **EBA (Egyszerű Banki Alkalmazás)** oktatási célra készült, egyszerű pénzkezelő alkalmazás. Az ablak valós időben mutatja az egyenleget, támogatja a betétet és kivétet, és helyben (memóriában) listáz egy tranzakció-előzményt időbélyeggel.

## 2. Hatókör
**Bele tartozik:** egyetlen számla kezelése, betét/kivét, azonnali validáció, üzenetszínek, helyi tranzakció-történet (nem perzisztált), UI-elemeken keresztül.  
**Nem tartozik bele:** több felhasználó, adatbázis vagy fájl perzisztencia, banki integráció, riportolás.

## 3. Szereplők
- **Felhasználó** – kezeli az egyenleget, indít betétet/kivétet.
- **Rendszer** – UI + üzleti logika (MVVM) + memória.

## 4. Funkcionális követelmények
- FR1: Egyenleg megjelenítése.
- FR2: Betét (pozitív, numerikus összeg; hibaüzenettel rossz adatnál).
- FR3: Kivét (pozitív, numerikus összeg; fedezetellenőrzés; hibaüzenettel hiánynál).
- FR4: Tranzakciók megjelenítése (dátum + idő, típus, összeg, új egyenleg) a futás ideje alatt.
- FR5: Hibajelzések és státusz üzenetek minden művelet után (színezett üzenet/keret).

## 5. Nem funkcionális követelmények
- Teljesítmény: indulási idő ~2s alatt; műveleti válaszidő < 200 ms.
- Megbízhatóság: műveletek atomiak; pénz `decimal` típus.
- Biztonság: nincs érzékeny adat tárolva; nincs hálózati kapcsolat.
- Használhatóság: egyszerű UI, azonnali visszajelzések, színezett gombok/üzenetek.
- Verziókezelés: Git.

## 6. Tervezési minta
- **MVVM**: Model (`EBA/Models.cs` - `Account`), ViewModel (`EBA/AccountViewModel.cs`), View (`EBA/MainWindow.xaml`).

## 7. Adatmodell
`Account`: `decimal Balance`; `Deposit(decimal)`, `Withdraw(decimal)` validációval és kivételekkel (negatív vagy fedezetlen összegnél hiba).

## 8. Validációs szabályok
- Összeg csak pozitív és numerikus: `DecimalPositiveValidationRule.TryValidate` (ViewModel). A hibaüzenet a UI-ban jelenik meg piros színnel; sikeres betét zöld, kivét narancs.
- Kivét csak fedezet mellett (modell oldali ellenőrzés).

## 9. Use case-ek
- UC1: Egyenleg megtekintése.
- UC2: Betét (összeg beírása, validáció, friss egyenleg vagy hiba).
- UC3: Kivét (összeg beírása, validáció + fedezet, friss egyenleg vagy hiba).
- UC4: Tranzakciók listázása (aktuális futásban).

## 10. Tesztek
- **Unit**: `EBA.Tests/AccountTests.cs` – kezdő egyenleg, sikeres betét/kivét, nem pozitív összeg, fedezetlen kivét.
- Futás: `dotnet test`

## 11. UI és funkcionalitás (összefoglalás)
- Színezett gombok: betét zöld, kivét narancs.
- Üzenetszín: sikeres betét zöld, kivét narancs, hiba piros; a mező kerete is ezt követi.
- Tranzakció-történet: dátum + idő, típus, összeg (előjellel), új egyenleg – `MainWindow.xaml`-ban listázva.
- Fejlesztők kredit: alul, középre igazítva.

## 12. Rendszerkörnyezet
- .NET 8.0
- WPF
- Visual Studio
- Git

## 13. Korlátozások
- Nincs adatmentés/perzisztencia; az előzmények csak futás közben élnek.
- Nincs több számla vagy felhasználó.

## 14. Továbbfejlesztési ötletek
- Perzisztens tranzakció-tárolás (fájl/SQLite).
- Összesítő statisztika (összegzett betét/kivét, darabszám).
- Export CSV-be a helyi történetből.
- Külön billentyűparancs kivétre (pl. Ctrl+Enter).

## 15. Fejlesztők
- Szabó Viktor Attila - RZT0AO
- Tamás Zsanett - Q4PTDR
