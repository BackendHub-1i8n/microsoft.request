namespace microsoft.request.Models;

public abstract record PokemonListResult(
    int Count,
    string? Next,
    string? Previous,
    List<PokemonListItem> Results
);

public abstract record PokemonListItem(string Name, string Url);