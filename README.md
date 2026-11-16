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

---

## Obecné podmínky pro projekt
* Návrh webové aplikace projektu (funkční požadavky, návrh entit/diagramu tříd/databáze). Můžete vytvořit dokument ve Wordu (nemusíte dělat diagramy v EA).
* Webová aplikace typu ASP.NET Core MVC (verze 10.x nebo vyšší).
* Aplikace může být vytvořena kompletně v této technologii, nebo lze využít jen pro back-end, např. ve formě Web API.
* Jedinou povolenou alternativou je vytvoření backendu v Javě (framework Spring MVC) nebo Python (Django MVC), anebo PHP (Laravel -> MVC!!!) - doporučeno jen pokud už s tímto máte zkušenosti!
* Vytvoření Area "Admin", ve které budou uloženy Controllery a View pro správu všech položek v databázi adminem (admin bude moct spravovat i data uživatele, ale nebude jim smět měnit hash hesla).
* Ve správě položek musí být implementována i editace položek.
* Bude vyřešena hlavně serverová validace (ale nejlépe i ta klientská), včetně vytvoření jednoho vlastního validačního atributu (tzn. takového, který jste vytvořili sami!).
* Bude umožněna registrace a přihlášení uživatele pomocí Identity nebo ekvivalentního frameworku -> celkem aspoň 2 role (admin, zákazník/klient, popř. manager/redaktor apod.).
* Prvky na stránce by měly být responzivní (pomocí Bootstrap nebo jiné technologie, anebo vlastním řešením). Pro front-end je možné použít jakýkoliv framework (např. Vue, React, Angular, SvelteKit apod.).
* Vypracovat projekt tak, aby řešení dostatečně pokrylo vybrané téma.
* Pokud si nejste jistí, tak konzultujte se mnou vypracovaný návrh/řešení ještě před obhajobou.
* **Nepovinné:** upload souboru/obrázku. (bonusový bod)
* **Nepovinné:** Vytvoření unit testů pro metody v aspoň jednom dostatečně složitém Controlleru (např. pro správu produktů). Unit testy musí být v samostatném projektu. (bonusový bod)
