# Agenție de Turism

Aplicație desktop (Windows Forms, C#) pentru gestionarea unei agenții de turism: evidența clienților, a pachetelor turistice disponibile și a rezervărilor efectuate.

## Ce face aplicația

- **Gestionează clienți (CRUD)** — adaugă, editează, șterge și listează turiști; fiecare client are un buget disponibil care se actualizează automat la fiecare rezervare.
- **Gestionează pachete turistice (CRUD)** — servicii de tip Hotel, Pensiune, Vilă, Apartament, Cabană sau Resort, fiecare cu preț/noapte, număr de nopți, rating, facilități (ex: Wi-Fi, mic dejun inclus) și număr de locuri disponibile, care scade automat pe măsură ce se fac rezervări.
- **Rezervări** — selectezi un client și un pachet turistic, iar aplicația calculează costul și validează automat:
  - dacă bugetul clientului acoperă costul rezervării
  - dacă mai sunt locuri disponibile în pachetul ales
- **Istoric rezervări** — afișează toate tranzacțiile efectuate de un anumit turist, într-un formular dedicat (`FormIstoric`).
- **Export/import date** — rezervările pot fi exportate sau importate în format **TXT**, **binar** sau **XML**.
- **Grafice** — generează vizual:
  - Venituri per destinație (RON)
  - Distribuția tipurilor de servicii (Hotel, Pensiune, Vilă etc.)
- **Rapoarte** — generează un document cu toate rezervările efectuate.

## Structura proiectului

| Fișier | Rol |
|---|---|
| `Agentie.cs` | Clasa centrală — ține baza de clienți, pachetele disponibile și rezervările; conține logica de vânzare (`RealizeazaVanzare`) |
| `Serviciu.cs` | Reprezintă un pachet turistic (hotel, pensiune etc.) |
| `Turist.cs` | Reprezintă un client al agenției |
| `Tranzactie.cs` | Reprezintă o rezervare efectuată (client + pachet + nr. persoane) |
| `Persoana.cs` | Clasă de bază pentru date personale |
| `ICalculCost.cs` | Interfață pentru calculul costului unui serviciu/tranzacții |
| `Form1.cs` / `Form1.Designer.cs` | Fereastra principală a aplicației |
| `FormIstoric.cs` / `FormIstoric.Designer.cs` | Fereastra cu istoricul rezervărilor unui turist |
| `Program.cs` | Punctul de pornire al aplicației |
| `date_test.xml` | Set de date de test pentru pornire rapidă |

## Concepte tehnice folosite

Proiectul e o bună demonstrație practică de OOP în C#:

- **Interfețe multiple** — `Serviciu` implementează `ICalculCost`, `IComparable`, `ICloneable` și `IEnumerable`
- **Supraîncărcare de operatori** — `operator +` pentru adăugarea unei facilități noi unui serviciu, conversie explicită la `decimal`
- **Serializare în mai multe formate** — export/import date în TXT, binar și XML (clase adnotate cu `[XmlRoot]`, `[XmlArray]`, `[XmlArrayItem]`)
- **Colecții legate de UI** — `BindingList<T>` pentru sincronizare automată cu controalele din Windows Forms
- **Validare de business logic** — verificări de capacitate și buget înainte de confirmarea unei rezervări
- **Vizualizare date** — grafice pentru venituri per destinație și distribuția tipurilor de servicii
- **Generare rapoarte** — export al rezervărilor într-un document

## Cum rulezi proiectul

1. Clonează repository-ul:
   ```bash
   git clone https://github.com/ulmeanubianca/Proiect-Agentie-Turism.git
   ```
2. Deschide `proiect.sln` în **Visual Studio**.
3. Restaurează pachetele NuGet (din `packages.config`), dacă e nevoie.
4. Rulează proiectul (F5) — se va deschide fereastra principală a aplicației.

## Tehnologii

- C# / .NET
- Windows Forms
- XML Serialization

