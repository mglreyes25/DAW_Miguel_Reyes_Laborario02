# Sistema de Control de Calidad — MVC (.NET)

Proyecto ASP.NET Core MVC (.NET 8) para gestión de inspecciones de calidad en fabricación.

## Cómo abrir el proyecto

1. Extrae este ZIP en tu carpeta de proyectos, por ejemplo:
   `C:\Users\TuUsuario\source\repos\`
2. Abre el archivo **SistemaControlCalidad.sln** con Visual Studio 2022/2026.
3. Espera a que Visual Studio restaure los paquetes NuGet automáticamente.
4. Presiona **F5** para ejecutar.
5. Se abrirá el navegador en `Calidad/Index` con 35 inspecciones precargadas.

## Notas técnicas

- El estilo (Bootstrap 5, jQuery, jQuery Validate) se carga vía **CDN** en `Views/Shared/_Layout.cshtml`,
  así que no depende de `libman.json` ni de archivos locales en `wwwroot`. Necesitas conexión a internet
  la primera vez que abras la página para que cargue el estilo.
- Los datos se guardan **en memoria** (no hay base de datos): al reiniciar la aplicación,
  los datos vuelven a su estado inicial (semilla de 35 registros).
- Si quieres cambiar el Target Framework (por ejemplo a `net10.0` si tu Visual Studio lo requiere),
  edita la primera línea de `<TargetFramework>` en `SistemaControlCalidad.csproj`.

## Si el proyecto no arranca (error de framework)

Ejecuta en una terminal, dentro de la carpeta `SistemaControlCalidad` (donde está el `.csproj`):

```
dotnet --list-sdks
```

Y confirma que el SDK usado coincide con el que aparece en `SistemaControlCalidad.csproj`
(`<TargetFramework>net8.0</TargetFramework>`). Si no tienes ese SDK, instálalo desde
https://dotnet.microsoft.com/download o ajusta el TargetFramework al SDK que sí tengas instalado.
