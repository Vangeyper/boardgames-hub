# BoardGames Hub

Aplicación web para gestionar colecciones de juegos de mesa, registrar partidas, calcular puntuaciones agregadas desde múltiples fuentes y sincronizar datos con BoardGameGeek.

Este proyecto forma parte de mi portfolio como desarrollador, siguiendo principios de Clean Architecture, SOLID, buenas prácticas de ingeniería y metodología Agile (Scrum).

- **Backend**: .NET 8 + Clean Architecture  
- **Frontend**: React + Vite + TypeScript + SWC  

Este README documenta el estado del proyecto al finalizar **Sprint 1**.

---

# 📁 Estructura del repositorio

/backend
/frontend
/docs
README.md

---

# 🟦 Backend (.NET 8)

## ✔ Tecnologías utilizadas
- .NET 8
- ASP.NET Core Web API
- Clean Architecture (Domain, Application, Infrastructure, Api)
- Nullable enabled
- Análisis de código .NET activado
- Certificado SSL de desarrollo habilitado

## ✔ Estructura del backend

backend/
BoardGamesHub.slnx
BoardGamesHub.Api/
BoardGamesHub.Application/
BoardGamesHub.Domain/
BoardGamesHub.Infrastructure/
Directory.Build.props

## ✔ Requisitos
- SDK .NET 8 instalado

## ▶ Ejecutar el backend

Desde la carpeta `/backend`:

```bash
dotnet build
dotnet run --project BoardGamesHub.Api

La API se ejecutará en HTTPS usando el certificado de desarrollo.