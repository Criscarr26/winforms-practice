# Prácticas de C# WinForms

Aplicación de escritorio en **C# (.NET Framework 4.7.2, Windows Forms)** desarrollada
en la asignatura FDPSS06 del ITLA. Un menú principal da acceso a un conjunto de
formularios de práctica que cubren los fundamentos del desarrollo de escritorio
en Windows.

## Formularios

| Formulario | Qué hace |
|---|---|
| `FrmLogin` | Inicio de sesión validado contra una tabla `USUARIO` en SQL Server (consulta parametrizada) |
| `FrmMenu` | Menú principal de navegación |
| `FrmCalcularEdad` | Calcula la edad a partir de la fecha de nacimiento |
| `FrmTransferir` | Simulador de transferencia de llamadas a departamentos por extensión |
| `FrmImagen` | Visor de imágenes |
| `FrmTexto` | Editor de texto básico |

## Requisitos

- Visual Studio 2019/2022 con la carga de trabajo de escritorio .NET
- .NET Framework 4.7.2
- SQL Server (solo para el login): una base de datos con la tabla
  `USUARIO (NOMBRECORTO, CLAVE)` y la cadena de conexión configurada en la
  clase `cnn`

## Ejecutar

Abrir `FDPSS06.csproj` en Visual Studio y presionar F5. Los formularios distintos
del login funcionan sin base de datos.

## Notas

- La consulta del login usa **parámetros** (`@usuario`) en lugar de concatenación
  de strings, para prevenir inyección SQL.

## Licencia

[MIT](LICENSE)
