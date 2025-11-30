# EBA – Egyszerű Banki Alkalmazás
WPF / C# beadandó projekt (MVVM minta)

UML és egyéb infók: **Beadandó feladat-EBA.docx**

## 1. Projekt áttekintése
Az **EBA (Egyszerű Banki Alkalmazás)** oktatási célú, egyszerű pénzkezelő alkalmazás.
Fő funkciók:
- aktuális egyenleg megjelenítése,
- pénz befizetése,
- pénz felvétele.

A rendszer nem tárol tranzakciókat, nem használ adatbázist, az egyenleg induláskor 0.

---

## 2. Hatókör
**Bele tartozik:** egyetlen számla kezelése, betét és kivét funkciók, validáció és hibaüzenetek.
**Nem tartozik bele:** több felhasználó, tartós adattárolás, tranzakciós napló, riportok/banki integráció.

---

## 3. Szereplők
- **Felhasználó** – kezeli az egyenleget.
- **Rendszer** – UI + üzleti logika + memória.

---

## 4. Funkcionális követelmények
- FR1: Egyenleg megjelenítése.
- FR2: Pénz befizetése (pozitív, numerikus összeg; hibaüzenet rossz adatnál).
- FR3: Pénz felvétele (pozitív, numerikus összeg; fedezetellenőrzés; hibaüzenet hiánynál).
- FR4: Tranzakciók nem rögzítése.
- FR5: Hibajelzések minden művelet után.

---

## 5. Nem funkcionális követelmények
- Teljesítmény: indulás ≤ 2s; műveleti válaszidő < 200 ms.
- Megbízhatóság: műveletek atomiak; pénzhez `decimal` típus.
- Biztonság: nincs érzékeny adat tárolva; nincs tranzakciós log.
- Használhatóság: egyszerű, érthető UI; azonnali inputvalidáció.
- Verziókezelés: Git.

---

## 6. Tervezési minta
- **MVVM**: Model (`EBA/Models.cs` → `Account`), ViewModel (`EBA/AccountViewModel.cs`, `EBA/ViewModels.cs`), View (`EBA/MainWindow.xaml`).

---

## 7. Adatmodell
`Account` osztály: `decimal Balance`; metódusok `Deposit(decimal)`, `Withdraw(decimal)` validációval és kivételekkel.

---

## 8. Validációs szabályok
- Összeg csak pozitív és numerikus lehet (UI: `DecimalPositiveValidationRule`; modell: kivétel dobás rossz értéknél).
- Kivét csak fedezet mellett.

---

## 9. Use Case-ek
- UC1: Egyenleg megtekintése.
- UC2: Betét (összeg beírása, ellenőrzés, friss egyenleg vagy hiba).
- UC3: Kivét (összeg beírása, fedezetellenőrzés, friss egyenleg vagy hiba).

---

## 10. Tesztek
- **Unit**: `EBA.Tests/AccountTests.cs` lefedi kezdő egyenleg, sikeres betét/kivét, nem pozitív összeg, fedezetlen kivét.
- **Teljesítmény/memória**: kis terhelésű, csak memória-in-memory műveletek; nem észlelhető extra allokáció a modellben (nincs perzisztencia).

---

## 11. Rendszerkörnyezet
- .NET 8.0
- WPF
- Visual Studio
- Git

---

## 12. Korlátozások
- Nincs adatmentés.
- Nincs több számla.
- Nincs hálózati/banki integráció.

---

## 13. Kockázatok
- Adatvesztés a persistencia hiánya miatt.
- Tranzakciók nem visszakövethetők.

---

## 14. Továbbfejlesztések
- Tartós adatmentés (fájl/JSON/SQLite).
- Felhasználói fiókok.
- Tranzakciós lista.
- Fejlettebb GUI.
- Mobil/webes verzió.
- Részletesebb hibakezelés.

---

## 15. Fejlesztői tapasztalatok
- Stabil, kis funkciókör, oktatási célra jó alap.
- MVVM miatt jól bővíthető.
