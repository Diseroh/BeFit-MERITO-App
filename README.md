# BeFit - Workout Tracking Application

Aplikacja webowa do śledzenia treningów, ćwiczeń i szczegółów treningowych. Zbudowana w ASP.NET Core MVC z wykorzystaniem Entity Framework Core i ASP.NET Core Identity.

## 📋 Spis treści

- [Funkcjonalności](#-funkcjonalności)
- [Wymagania](#-wymagania)
- [Instalacja](#-instalacja)
- [Konfiguracja](#-konfiguracja)
- [Użycie](#-użycie)
- [Struktura projektu](#-struktura-projektu)
- [Technologie](#-technologie)
- [Autorzy](#-autorzy)

## ✨ Funkcjonalności

### Ćwiczenia (Exercises)
- **Przeglądanie**: Wszyscy użytkownicy (również niezalogowani) mogą przeglądać listę ćwiczeń
- **Zarządzanie**: Tylko administratorzy mogą tworzyć, edytować i usuwać ćwiczenia
- **Walidacja**: Nazwa ćwiczenia musi mieć od 2 do 100 znaków

### Sesje treningowe (Workout Sessions)
- **Tworzenie**: Użytkownicy mogą tworzyć sesje treningowe z datą rozpoczęcia i zakończenia
- **Przeglądanie**: Wyświetlanie wszystkich sesji treningowych użytkownika
- **Edycja i usuwanie**: Pełne operacje CRUD dla własnych sesji
- **Czas trwania**: Automatyczne obliczanie czasu trwania treningu
- **Dostęp**: Działa bez wymaganego logowania (dane są opcjonalnie powiązane z użytkownikiem)

### Szczegóły treningu (Workout Session Details)
- **Tworzenie**: Dodawanie szczegółów do sesji treningowych (ćwiczenie, waga, serie, powtórzenia)
- **Powiązanie**: Każdy szczegół jest powiązany z sesją treningową i ćwiczeniem
- **Walidacja**:
  - Waga: 0.01 - 1000 kg
  - Liczba serii: 1 - 100
  - Powtórzenia: 1 - 1000
- **Dostęp**: Działa bez wymaganego logowania

### Uwierzytelnianie i autoryzacja
- **Rejestracja i logowanie**: Standardowy system użytkowników z ASP.NET Core Identity
- **Rola administratora**: Specjalna rola dla zarządzania ćwiczeniami
- **Tryb testowy**: Przycisk "Login as Admin" na stronie głównej dla łatwego testowania

## 🔧 Wymagania

- **.NET 8.0 SDK** lub nowszy
- **SQL Server** (LocalDB jest używany domyślnie) lub pełna instancja SQL Server
- **Visual Studio 2022** (zalecane) lub **Visual Studio Code** z rozszerzeniem C#
- **Windows** (dla LocalDB) lub odpowiednia konfiguracja SQL Server dla innych systemów

## 📦 Instalacja

### 1. Sklonuj repozytorium

```bash
git clone https://github.com/twoj-username/BeFit.git
cd BeFit
```

### 2. Przywróć pakiety NuGet

```bash
dotnet restore
```

### 3. Skonfiguruj bazę danych

Edytuj plik `appsettings.json` i upewnij się, że connection string jest poprawny:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BeFitDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. Utwórz i zaktualizuj bazę danych

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Jeśli migracje już istnieją, możesz pominąć pierwsze polecenie i wykonać tylko:

```bash
dotnet ef database update
```

### 5. Uruchom aplikację

```bash
dotnet run
```

Aplikacja będzie dostępna pod adresem:
- `https://localhost:5001`
- `http://localhost:5000`

## ⚙️ Konfiguracja

### Connection String

Domyślnie aplikacja używa SQL Server LocalDB. Aby użyć innej bazy danych, zmień connection string w `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=NAZWA_SERWERA;Database=BeFitDb;User Id=UZYTKOWNIK;Password=HASLO;Trusted_Connection=false;MultipleActiveResultSets=true"
  }
}
```

### Ustawienia Identity

Ustawienia hasła i użytkownika można zmienić w pliku `Program.cs`:

```csharp
builder.Services.AddDefaultIdentity<IdentityUser>(options => 
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
```

## 🚀 Użycie

### Pierwsze kroki

1. **Uruchom aplikację** używając `dotnet run`
2. **Zarejestruj się** jako nowy użytkownik (link "Register" w menu)
3. **Zaloguj się** używając swoich danych
4. **Zostań administratorem** (opcjonalnie):
   - Przejdź na stronę główną
   - Kliknij przycisk "🔑 Login as Admin (Test Mode)"
   - Zostaniesz automatycznie dodany do roli administratora

### Zarządzanie ćwiczeniami (tylko dla administratorów)

1. Przejdź do sekcji **Exercises**
2. Kliknij **"Create New"** aby dodać nowe ćwiczenie
3. Wypełnij formularz (nazwa ćwiczenia: 2-100 znaków)
4. Użyj przycisków **Edit** i **Delete** do zarządzania istniejącymi ćwiczeniami

### Tworzenie sesji treningowej

1. Przejdź do sekcji **My Workouts**
2. Kliknij **"Create New"**
3. Wypełnij formularz:
   - **Start Date/Time**: Data i godzina rozpoczęcia treningu (wymagane)
   - **End Date/Time**: Data i godzina zakończenia (opcjonalne)
4. Kliknij **"Create"**

### Dodawanie szczegółów treningu

1. Przejdź do sekcji **Workout Details**
2. Kliknij **"Create New"**
3. Wypełnij formularz:
   - **Workout Session**: Wybierz sesję treningową
   - **Exercise**: Wybierz ćwiczenie
   - **Weight**: Waga w kg (0.01 - 1000)
   - **Number of Sets**: Liczba serii (1 - 100)
   - **Repetitions**: Liczba powtórzeń (1 - 1000)
4. Kliknij **"Create"**

## 📁 Struktura projektu

```
BeFit/
├── Areas/
│   └── Identity/
│       └── Pages/
│           └── Account/              # Strony logowania, rejestracji
├── Controllers/                      # Kontrolery MVC
│   ├── ExerciseController.cs
│   ├── HomeController.cs
│   ├── WorkoutSessionController.cs
│   └── WorkoutSessionDetailController.cs
├── Data/
│   └── ApplicationDbContext.cs      # Kontekst bazy danych
├── Migrations/                       # Migracje Entity Framework
├── Models/                          # Modele danych
│   ├── Exercise.cs
│   ├── WorkoutSession.cs
│   └── WorkoutSessionDetail.cs
├── Views/                           # Widoki Razor
│   ├── Exercise/
│   ├── Home/
│   ├── Shared/
│   ├── WorkoutSession/
│   └── WorkoutSessionDetail/
├── wwwroot/                         # Pliki statyczne (CSS, JS)
├── appsettings.json                 # Konfiguracja aplikacji
├── Program.cs                        # Punkt wejścia aplikacji
└── BeFit.csproj                     # Plik projektu
```

## 🛠️ Technologie

- **ASP.NET Core 8.0 MVC** - Framework webowy
- **Entity Framework Core 8.0** - ORM do pracy z bazą danych
- **ASP.NET Core Identity** - System uwierzytelniania i autoryzacji
- **SQL Server / LocalDB** - Baza danych
- **Bootstrap 5.3** - Framework CSS
- **jQuery 3.7** - Biblioteka JavaScript
- **jQuery Validation** - Walidacja formularzy po stronie klienta

## 🔐 Autoryzacja

### Zasady dostępu

- **Exercises**:
  - Przeglądanie: Wszyscy (również niezalogowani)
  - Tworzenie/Edycja/Usuwanie: Tylko administratorzy

- **Workout Sessions**:
  - Wszystkie operacje: Dostępne dla wszystkich (również niezalogowanych)
  - Zalogowani użytkownicy widzą tylko swoje sesje w filtrach

- **Workout Session Details**:
  - Wszystkie operacje: Dostępne dla wszystkich (również niezalogowanych)
  - Zalogowani użytkownicy widzą tylko swoje szczegóły w filtrach

### Rola Administratora

Rola "Administrator" jest automatycznie tworzona przy starcie aplikacji. Aby nadać użytkownikowi rolę administratora:

1. **Tryb testowy** (zalecane dla testów):
   - Zaloguj się jako użytkownik
   - Przejdź na stronę główną
   - Kliknij "🔑 Login as Admin (Test Mode)"

2. **Programowo** (dla produkcji):
   ```csharp
   var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
   var user = await userManager.FindByEmailAsync("email@example.com");
   await userManager.AddToRoleAsync(user, "Administrator");
   ```

## 📝 Walidacja

Wszystkie modele zawierają atrybuty walidacji:

- **Exercise**: Nazwa wymagana, 2-100 znaków
- **WorkoutSession**: Data rozpoczęcia wymagana
- **WorkoutSessionDetail**: 
  - Waga: wymagana, zakres 0.01-1000 kg
  - Liczba serii: wymagana, zakres 1-100
  - Powtórzenia: wymagane, zakres 1-1000

## 🐛 Rozwiązywanie problemów

### Problem: Błąd połączenia z bazą danych

**Rozwiązanie**: 
- Upewnij się, że SQL Server LocalDB jest zainstalowany i uruchomiony
- Sprawdź connection string w `appsettings.json`
- Uruchom: `sqllocaldb start mssqllocaldb`

### Problem: Migracje nie działają

**Rozwiązanie**:
- Upewnij się, że masz zainstalowane narzędzia EF Core: `dotnet tool install --global dotnet-ef`
- Sprawdź, czy connection string jest poprawny
- Usuń folder `Migrations` i utwórz migracje od nowa (tylko jeśli baza jest pusta)

### Problem: Nie można skompilować projektu

**Rozwiązanie**:
- Upewnij się, że masz zainstalowany .NET 8.0 SDK
- Przywróć pakiety: `dotnet restore`
- Sprawdź, czy wszystkie pliki projektu są kompletne

## 📄 Licencja

Ten projekt został stworzony w celach edukacyjnych.

## 👤 Autorzy

- Michał Rojewski nr albumu 149118

---

**Uwaga**: Ta aplikacja została stworzona w celach testowych i edukacyjnych. W środowisku produkcyjnym należy zastosować odpowiednie środki bezpieczeństwa.
