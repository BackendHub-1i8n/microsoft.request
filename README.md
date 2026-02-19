# PokéCLI — C# Async CLI con Spectre.Console

## Arquitectura del proyecto

```
PokemonCli/
├── Commands/
│   ├── GetPokemonCommand.cs
│   ├── ListMovesCommand.cs
│   └── SearchCommand.cs
├── Models/
│   ├── Pokemon.cs
│   └── PokemonListResult.cs
├── Services/
│   ├── IApiClient.cs
│   ├── ApiClient.cs          ← genérico, reutilizable
│   ├── IPokemonService.cs
│   └── PokemonService.cs
├── Display/
│   └── PokemonRenderer.cs    ← toda la UI Spectre aquí
├── Infrastructure/
│   └── ServiceExtensions.cs
└── Program.cs
```