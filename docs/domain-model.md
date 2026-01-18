# Modelo de Dominio — BoardGames Hub

Este documento describe las entidades principales del dominio y sus relaciones para la Fase 1 del proyecto.

## Entidades principales

### User
- Id
- Username
- Email
- PasswordHash
- ScoreWeights (ponderaciones personalizadas)

### Game
- Id
- Name
- YearPublished
- ThumbnailUrl
- BggId
- BggRank
- Description (opcional)

### CollectionItem
- Id
- UserId
- GameId
- DateAdded
- Notes

### PlaySession
- Id
- GameId
- UserId
- Date
- Duration
- Notes

### PlayParticipant
- Id
- PlaySessionId
- PlayerName
- Score
- Winner (bool)

### ScoreEntry
- Id
- GameId
- SourceType (Play, Vote, BGG)
- Value
- Weight
- Date

### BGGSyncJob
- Id
- UserId
- StartedAt
- FinishedAt
- Status

## Relaciones

- Un usuario tiene muchos CollectionItems.
- Un juego tiene muchas partidas (PlaySessions).
- Una partida tiene muchos participantes.
- Un juego tiene múltiples ScoreEntries provenientes de distintas fuentes.
- Un usuario puede votar un juego (ScoreEntry con SourceType = Vote).
- Un juego puede tener datos externos de BGG.

## Reglas de negocio iniciales

- La puntuación final de un juego = suma ponderada de todas las fuentes.
- La sincronización con BGG no sobrescribe datos locales sin confirmación.
- Las partidas deben validar:
  - fecha,
  - juego existente,
  - participantes.
- Las ponderaciones de puntuación son configurables por usuario.
