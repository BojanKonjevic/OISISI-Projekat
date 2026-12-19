# OISISI projekat 2026/2027

Informacioni sistem uprave sajma knjiga. C#, MVC.

## Struktura

| Projekat        | Sadrzaj                                                  |
| --------------- | -------------------------------------------------------- |
| `Core`          | Modeli, servisi, DAO, interfejsi i helperi. Bez UI koda. |
| `ConsoleClient` | Konzolni interfejs: `Controllers`, `Program.cs`.         |
| `WpfClient`     | WPF interfejs (drugi domaci): `Views`, `MainWindow`.     |

Obim: domaci 2

## Pokretanje

```
dotnet build
dotnet run --project ConsoleClient
```

## Podela rada

- Bojan Konjevic: `#posetilac`, `#kupovina`, `#izdavac`.
- Luna Sabani: `#adresa`, `#autor`, `#knjiga`.
