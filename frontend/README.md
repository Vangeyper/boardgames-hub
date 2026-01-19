# React + TypeScript + Vite

## Tecnologías utilizadas
React 18
Vite 5
TypeScript
SWC
React Query
ESLint (Flat Config)
Prettier

## Estructura del frontend
Código
frontend/
  index.html
  vite.config.js
  tsconfig.json
  eslint.config.js
  .prettierrc
  src/

## Ejecutar el frontend
Desde la carpeta /frontend:

  bash
  npm install
  npm run dev
Abrir la URL que muestra Vite (normalmente http://localhost:5173).

## Convenciones de commits
Este proyecto utiliza Conventional Commits para mantener un historial claro y consistente.

Tipos principales:
  feat: nueva funcionalidad
  fix: corrección de errores
  docs: cambios en documentación
  style: formato (sin cambios de lógica)
  refactor: cambios internos sin alterar funcionalidad
  test: añadir o modificar tests
  chore: tareas de mantenimiento

Ejemplo
  Código
  feat(collection): add game to collection use case