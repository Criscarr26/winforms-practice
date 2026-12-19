# C# WinForms practice

Desktop application in **C# (.NET Framework 4.7.2, Windows Forms)** built for
course FDPSS06 at ITLA. A main menu gives access to a set of practice forms
covering the fundamentals of Windows desktop development.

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
  `cnn` class

## Status

First-year coursework, kept as a reference and no longer maintained. The published copy **does not build as
is**: the project file references three `.resx` files and some image paths that are not in the repository.
The source code of every form is complete and can be read here.

## Notes

- The login query uses **parameters** (`@usuario`) instead of string
  concatenation, to prevent SQL injection.

## License

[MIT](LICENSE)
