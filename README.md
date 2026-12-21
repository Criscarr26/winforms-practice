# C# WinForms Practice

Desktop application in **C# (.NET Framework 4.7.2, Windows Forms)** built for
course FDPSS06 at ITLA. A main menu gives access to a set of practice forms
covering the fundamentals of Windows desktop development. The interface is
in English; the screenshots below were taken before the translation and still
show the original Spanish labels.

| Login | Age calculator | Call transfer |
|---|---|---|
| ![Login form](docs/FrmLogin.png) | ![Age calculator](docs/FrmCalcularEdad.png) | ![Call transfer](docs/FrmTransferir.png) |

## Problem and purpose

This project demonstrates a small set of common desktop workflows: a
parameterized SQL Server login, age calculation, call-transfer lookup, image
viewer, and text-file handling. The forms are independent examples launched
from the main menu.

## Forms

| Form | What it does |
|---|---|
| `FrmLogin` | Login validated against a `USUARIO` table in SQL Server (parameterized query) |
| `FrmMenu` | Main navigation menu |
| `FrmCalcularEdad` | Computes age from the date of birth |
| `FrmTransferir` | Simulator for transferring calls to departments by extension |
| `FrmImagen` | Image viewer |
| `FrmTexto` | Basic text editor |

## Requirements

- Visual Studio 2019/2022 with the .NET desktop workload
- .NET Framework 4.7.2
- SQL Server (login only): a database with the table
  `USUARIO (NOMBRECORTO, CLAVE)` and the connection string configured in the
  `FDPSS06_SQL_CONNECTION` environment variable

## Status

First-year coursework, kept as a reference. It builds and runs from a clean clone: earlier versions did not,
because the project file referenced packages that were not used, `.resx` files that did not exist and images in
another folder.

## Run

Open `FDPSS06.csproj` in Visual Studio and press F5, or build from a Developer Command Prompt:

```bat
msbuild FDPSS06.csproj -p:Configuration=Release
bin\Release\FDPSS06.exe
```

The program starts with the login, which needs a SQL Server database with `USUARIO (NOMBRECORTO, CLAVE)`;
credentials are not included in this repository. Set `FDPSS06_SQL_CONNECTION` to a connection string for your own
database before launching the app. For example:

```text
Server=<server>;Database=<database>;Integrated Security=True
```

The other forms need no database. The user interface test below opens them without the login.

## How it works

`Program.Main` starts the login form, which opens the navigation menu after a
successful database check. The age form accepts a birth date in `ddMMyyyy`
format and delegates calculation to `AgeCalculator`, which validates the date
and calculates completed years. Other forms demonstrate image selection,
extension lookup, and text-file operations.

## Stack and structure

- C# and Windows Forms on .NET Framework 4.7.2
- ADO.NET `SqlConnection` and parameterized `SqlCommand` for login
- `Classes/` contains reusable logic; `formularios/` contains forms and their
  designer files; `Properties/` contains embedded resources and settings.
- `tests/AgeCalculator.Tests/` is a package-free .NET console test harness for
  the age-calculation logic.

## Tests

The age calculation has its own checks, which run on any platform with .NET 9 or later:

```powershell
dotnet run --project tests/AgeCalculator.Tests/AgeCalculator.Tests.csproj
```

They cover dates before, on, and after birthdays, leap-day handling, malformed dates, and future dates.

The user interface test opens the six forms of the compiled program, calculates an age and transfers a call by
pressing the real buttons:

```powershell
powershell -STA -ExecutionPolicy Bypass -File tests\ui-smoke.ps1 -Exe bin\Release\FDPSS06.exe
```

The login against a SQL Server and the dialogs of the image viewer and the text editor are not covered.

## Example

Input `18061990` with today's date set to June 18, 2026 returns `36`. Invalid
dates show a validation message instead of crashing the form.

## Synthetic data and simulations

No synthetic user accounts, sample database, or simulated SQL Server is
included. The login form requires a database supplied by the person running it.

## Limitations and next steps

- The project targets Windows and .NET Framework 4.7.2; the forms cannot run on
  macOS or Linux.
- SQL Server and its `USUARIO` table are external prerequisites.
- The login demonstration compares directly with the `CLAVE` value; it does
  not implement password hashing or account lockout.
- Next steps: hash the passwords, and add a script that creates a sample database for the login.

## Notes

- The login query uses **parameters** (`@usuario`) instead of string
  concatenation, to prevent SQL injection.
- The login example compares the entered password with the `CLAVE` value read
  from the database. It demonstrates parameterized data access, not a production
  password-storage design.

## License

[MIT](LICENSE)
