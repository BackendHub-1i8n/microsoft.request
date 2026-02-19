using microsoft.request.Models;

namespace microsoft.request.Types;

public interface IPokemonService
{
    Task<Pokemon?> GetPokemonAsync(string nameOrId, CancellationToken cancellationToken = default);
    Task<PokemonListResult?> ListAsync(int limit = 20, int offset = 0, CancellationToken cancellationToken = default);
    Task<Stream?> GetPokemonImageAsync(string url, CancellationToken cancellationToken = default);
}