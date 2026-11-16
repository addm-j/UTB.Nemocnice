# Návrh nemocničního systému

## Funkční požadavky
* **Registrace pacienta:** Systém umožní registraci nového pacienta a vytvoření jeho karty (osobní údaje, pojišťovna).
* **Rezervace vyšetření/očkování:** Pacienti se mohou objednat na dostupné termíny vyšetření nebo očkování.
* **Správa termínů (Lékař/Sestra):** Personál může vypisovat nové termíny a spravovat existující.
* **Karta pacienta:** Zobrazení historie vyšetření, předepsaných léků a záznamů o očkování.
* **Vkládání výsledků:** Lékař může vložit výsledek vyšetření k danému termínu.
* **Správa oddělení a personálu:** Administrátor může spravovat oddělení nemocnice a přiřazovat k nim personál.
* **Role a oprávnění:** Systém rozlišuje uživatele s různými rolemi (Pacient, Lékař, Zdravotní sestra, Administrátor).

## Návrh entit
Následující návrh představuje hlavní doménové entity.

### Patient (Pacient)
* `FirstName` (string) - Jméno
* `LastName` (string) - Příjmení
* `BirthDate` (DateTime) - Datum narození
* `InsuranceNumber` (string) - Číslo pojištěnce
* `UserId` (string, FK) - Vazba na Identity User (pokud má účet)

### Doctor (Lékař)
* `FirstName` (string) - Jméno
* `LastName` (string) - Příjmení
* `Specialization` (string) - Specializace (např. Kardiolog)
* `DepartmentId` (int, FK) - Vazba na oddělení
* `UserId` (string, FK) - Vazba na Identity User

### Department (Oddělení)
* `Name` (string) - Název oddělení (např. Chirurgie, Pediatrie)
* `Description` (string) - Popis oddělení

### Appointment (Termín/Vyšetření)
* `DateTime` (DateTime) - Datum a čas termínu
* `PatientId` (int?, FK) - Kdo je objednán (null pokud je volný)
* `DoctorId` (int, FK) - Který lékař termín vypsal
* `Type` (enum) - Typ (Vyšetření, Očkování, Kontrola)
* `Status` (enum) - Stav (Volno, Rezervováno, Dokončeno, Zrušeno)

### MedicalRecord (Záznam z vyšetření / Karta pacienta)
* `PatientId` (int, FK) - Pacient, kterého se záznam týká
* `DoctorId` (int, FK) - Lékař, který záznam vytvořil
* `AppointmentId` (int?, FK) - Vazba na konkrétní vyšetření (volitelně)
* `Date` (DateTime) - Datum záznamu
* `Diagnosis` (string) - Diagnóza
* `Prescription` (string) - Předepsané léky/léčba
* `Notes` (string) - Podrobné poznámky lékaře

### Vaccination (Očkování)
* `PatientId` (int, FK) - Očkovaný pacient
* `VaccineName` (string) - Název vakcíny
