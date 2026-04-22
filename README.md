# SzpitalEmployeeCardGenerator

Prosta aplikacja WinForms (.NET 10), ktora generuje karte pracownicza jako BMP.
Generator zwraca wynik jako tablica bajtow (`byte[]`), a aplikacja pokazuje podglad i pozwala zapisac plik.

## Wymagania

- .NET SDK 10
- Windows (projekt `net10.0-windows`)

## Uruchomienie

```powershell
dotnet build
dotnet run --project .\SzpitalEmployeeCardGenerator\SzpitalEmployeeCardGenerator.csproj
```

## Pliki

- `SzpitalEmployeeCardGenerator/EmployeeCardGenerator.cs` - logika generowania karty (zwraca `byte[]`)
- `SzpitalEmployeeCardGenerator/MainForm.cs` - interfejs okienkowy (podglad i zapis BMP)
- `SzpitalEmployeeCardGenerator/assets/logo.png` - logo uzywane na karcie
