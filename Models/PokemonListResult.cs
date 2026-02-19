namespace microsoft.request.Models;

public record PokemonListResult(
    int Count,
    string? Next,
    string? Previous,
    List<PokemonListItem> Results
);

public record PokemonListItem(string Name, string Url);