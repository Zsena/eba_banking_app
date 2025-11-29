# EBA – Egyszerű Banki Alkalmazás  
WPF / C# beadandó projekt

UML és egyéb infók itt: **Beadandó feladat-EBA.docx**

## 1. Projekt áttekintése
Az **EBA (Egyszerű Banki Alkalmazás)** egy oktatási célú, egyszerű pénzkezelő alkalmazás.  
Fő funkciói:
- aktuális egyenleg megjelenítése,
- pénz befizetése,
- pénz felvétele.

A rendszer nem tárol tranzakciókat, nem használ adatbázist, és az egyenleg minden indításkor 0-ról indul.

---

## 2. Hatókör
**Bele tartozik:**
- Egyetlen számla egyenlegének kezelése.
- Betét és kivét funkciók.
- Validáció, hibaüzenetek.

**Nem tartozik bele:**
- Több felhasználó kezelése.
- Tartós adattárolás.
- Tranzakciós naplózás.
- Riportok, exportok, banki integráció.

---

## 3. Szereplők
- **Felhasználó** – aki kezeli az egyenleget.
- **Rendszer** – UI + üzleti logika + memória.

---

## 4. Funkcionális követelmények

### FR1 – Egyenleg megjelenítése
A felhasználó látja a jelenlegi egyenleget.

### FR2 – Pénz befizetése
- Csak pozitív, numerikus összeg adható meg.
- Siker esetén az egyenleg növekszik.
- Hibás adat → hibaüzenet.

### FR3 – Pénz felvétele
- Csak pozitív, numerikus összeg adható meg.
- Csak akkor vonható le, ha van fedezet.
- Fedezet hiányában hibaüzenet.

### FR4 – Tranzakciók nem rögzítése
A rendszer nem tárol tranzakciós listát vagy naplót.

### FR5 – Hibajelzések
Minden művelet után a felhasználó visszajelzést kap.

---

## 5. Nem funkcionális követelmények

### Teljesítmény
- Indítás: max. 2 másodperc.
- Műveleti válaszidő: < 200 ms.

### Megbízhatóság
- Műveletek atomiak.
- Csak `decimal` típus használható pénzhez.

### Biztonság
- Nem tárol érzékeny adatot.
- Nem készül log a tranzakciókról.

### Használhatóság
- Egyszerű, könnyen érthető UI.
- Azonnali input validáció.

### Verziókezelés
- A fejlesztés Git használatával történik.

---

## 6. Adatmodell

### `Account` osztály
- **Tulajdonság:**
  - `decimal Balance`
- **Metódusok:**
  - `Deposit(decimal amount)`
  - `Withdraw(decimal amount)`

A metódusok validálnak, hibánál kivételt vagy hibaüzenetet adnak.

---

## 7. Validációs szabályok
- Az összeg csak pozitív lehet.
- Numerikus input kötelező.
- Kivét csak akkor hajtható végre, ha van elegendő egyenleg.

---

## 8. Use Case-ek

### UC1 – Egyenleg megtekintése
- A felhasználó elindítja a programot.
- A főképernyő mutatja az egyenleget.

### UC2 – Betét
- A felhasználó beír összeget → „Betét”.
- Validáció → egyenleg frissül vagy hiba.

### UC3 – Kivét
- A felhasználó beír összeget → „Kivét”.
- Fedezet ellenőrzés → levonás vagy hiba.

---

## 9. Tesztesetek

### TC1 – Kezdő egyenleg
- Indításkor az egyenleg: 0.00

### TC2 – Sikeres betét
- Betét: 1000 → Egyenleg: +1000

### TC3 – Fedezetlen kivét
- Kivét: 5000 (egyenleg: 1000) → hiba

### TC4 – Nem numerikus input
- Hibaüzenet, egyenleg változatlan.

---

## 10. Rendszerkörnyezet
- .NET 8.0
- WPF
- Visual Studio
- Git verziókezelés

---

## 11. Korlátozások
- Nincs adatmentés.
- Nincs több számla.
- Nincs hálózati vagy banki integráció.

---

## 12. Kockázatok
- Adatvesztés, mert nincs persistencia.
- Tranzakciók nem visszakövethetők.

---

## 13. Továbbfejlesztési lehetőségek
- Tartós adatmentés (fájl, JSON, SQLite).
- Felhasználói fiókok.
- Tranzakciós lista.
- Fejlettebb GUI.
- Mobil/webes verzió.
- Részletesebb hibakezelés.

---

## 14. Fejlesztői tapasztalatok összegzése
- Az alkalmazás stabil, hibákat jól kezeli.
- Könnyen továbbfejleszthető.
- Minimális funkciók, de jó alap oktatási célokra.