# Restoran API: rezervacije iz slobodnog teksta

Studentski projekat iz predmeta Napredne .NET tehnologije (FON).

ASP.NET Core Web API za restoran: stolovi, jelovnik i rezervacije, sa prijavom korisnika preko JWT tokena. Pored običnog unosa, rezervacija može da se napravi i iz rečenice koju gost napiše, na primer:

> Treba mi sto za četvoro u petak oko 20h, na ime Marko

Lokalni jezički model (`qwen2.5:7b` preko Ollame) iz teksta izdvaja ime, broj gostiju, datum i vreme. Izdvojeni podaci postaju ista komanda kao kod običnog unosa i prolaze istu validaciju i poslovna pravila.

## Istraživačka tema: structured output

Projekat poredi dva načina da se od modela dobiju strukturirani podaci:

| Pristup | Kako radi |
|---|---|
| `prompt` | Prompt rečima opisuje JSON format, a odgovor ide u `JsonSerializer.Deserialize`. |
| `structured` | `IChatClient.GetResponseAsync<ReservationDraft>`: JSON šema nastaje iz C# tipa i šalje se modelu uz zahtev. |

Konzolna aplikacija `Restaurant.Experiment` pokreće oba pristupa na istih 5 tekstova, po 3 puta, i rezultate upisuje u CSV.

## Arhitektura

| Projekat | Sadržaj |
|---|---|
| `Restaurant.Domain` | entiteti i enumi |
| `Restaurant.Application` | komande, upiti, handleri (MediatR), validatori (FluentValidation), DTO, interfejsi |
| `Restaurant.Infrastructure` | EF Core, migracije, repozitorijumi, Unit of Work, Identity, JWT, parseri za jezički model |
| `Restaurant.Api` | kontroleri, middleware za greške, DI, Swagger |
| `Restaurant.Experiment` | konzolna aplikacija za merenje |

## Potrebni alati

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB. Dolazi uz Visual Studio (radno okruženje „ASP.NET and web development“), a može se instalirati i posebno.
- EF Core alat za komandnu liniju:
  ```bash
  dotnet tool install --global dotnet-ef
  ```
- [Ollama](https://ollama.com) i model `qwen2.5:7b`. Potrebni su samo za rezervaciju iz teksta i za merenje. Ostatak API-ja radi i bez njih.
  ```bash
  ollama pull qwen2.5:7b
  ```
- Visual Studio 2026 nije obavezan, sve može da se pokrene iz komandne linije.

## Pokretanje

### 1. Preuzimanje koda

```bash
git clone https://github.com/KaLu4721/ResturantAPI.git
cd ResturantAPI
```

### 2. Tajne (user-secrets)

JWT ključ i lozinka početnog admina nisu u repozitorijumu. Postavljaju se lokalno:

```bash
dotnet user-secrets set "Jwt:Key" "<nasumičan tekst od najmanje 32 znaka>" --project Restaurant.Api
dotnet user-secrets set "Admin:Password" "<lozinka admina>" --project Restaurant.Api
```

Lozinka admina mora da ima najmanje 6 znakova, veliko i malo slovo, cifru i specijalni znak. Admin se pravi pri prvom pokretanju, sa email adresom `admin@restoran.local` iz `appsettings.json`.

### 3. Baza

Baza `RestaurantDb` pravi se na LocalDB-u iz migracija, zajedno sa početnim stolovima i jelovnikom:

```bash
dotnet ef database update --project Restaurant.Infrastructure --startup-project Restaurant.Api
```

### 4. API

```bash
dotnet run --project Restaurant.Api
```

Swagger je na adresi <http://localhost:5098/swagger>.

1. Pozovite `POST /api/auth/register` ili `POST /api/auth/login` i kopirajte `token` iz odgovora.
2. Kliknite **Authorize** i nalepite samo token, bez reči `Bearer`.
3. Rezervaciju iz teksta napravite preko `POST /api/reservations/from-text?mode=prompt` ili `?mode=structured`, sa telom:
   ```json
   { "text": "Treba mi sto za četvoro u petak oko 20h, na ime Marko" }
   ```

Ollama mora da radi na `http://localhost:11434`. Ako nije dostupna, endpoint vraća 503.

### 5. Merenje

```bash
dotnet run --project Restaurant.Experiment
```

Merenje ne koristi bazu, samo Ollamu. Vreme je fiksirano na sredu 16.12.2026. u 12:00, da bi „petak“ uvek značio isti datum. Rezultati se upisuju u `results.csv` i `results-strict.csv`, u folderu iz kog je komanda pokrenuta. Ako tu već postoje, biće prepisani.

## Konfiguracija

Adresa Ollame i naziv modela nalaze se u `appsettings.json`, u projektima `Restaurant.Api` i `Restaurant.Experiment`:

```json
"Ollama": {
  "Url": "http://localhost:11434",
  "Model": "qwen2.5:7b"
}
```
