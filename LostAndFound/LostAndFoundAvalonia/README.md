# Lost & Found – Avalonia UI

WPF-Projekt portiert auf **Avalonia 11** (plattformübergreifend, kein Windows-only).

## Voraussetzungen

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022, Rider oder VS Code mit C# Extension

## Starten

### 1. Backend starten
```bash
cd Backendv3/Backendv3
dotnet run
```
Läuft auf `http://localhost:5290`

### 2. Frontend starten
```bash
cd LostAndFoundAvalonia   # (dieses Verzeichnis)
dotnet run
```

Oder in Visual Studio / Rider: Solution öffnen → `LostAndFoundAvalonia.csproj` als Startprojekt setzen → Run.

## Änderungen gegenüber dem WPF-Original

| WPF                            | Avalonia                                      |
|-------------------------------|-----------------------------------------------|
| `*.xaml` / `*.xaml.cs`        | `*.axaml` / `*.axaml.cs`                     |
| `System.Windows.MessageBox`   | Eigener `DialogHelper` (Avalonia-Fenster)     |
| `CommandManager.RequerySuggested` | Manuelles `RaiseCanExecuteChanged()`      |
| `BooleanToVisibilityConverter` | `IsVisible="{Binding ...}"`                  |
| `DataTrigger` in Styles        | Klassen-Bindings (`Classes.xyz={...}`)        |
| `DatePicker.SelectedDate` (DateTime) | `DatePicker.SelectedDate` (DateTimeOffset?) |
| `net8.0-windows`              | `net8.0` (plattformunabhängig)                |

## Optik & Logik

Identisch zum Original: dieselben Farben (`#2D3748`, `#48BB78`, `#E53E3E` etc.),
dieselben drei Fenster (MainWindow, ItemDetailWindow, ClaimsWindow),
dieselbe MVVM-Struktur mit RelayCommand, INotifyPropertyChanged und HttpClient gegen die REST-API.
