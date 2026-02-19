using microsoft.request.Models;
using microsoft.request.Types;

namespace microsoft.request.Services;

public sealed class PokemonService(IApiClient apiClient): IPokemonService
{

    public Task<Pokemon?> GetPokemonAsync(string nameOrId, CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<Pokemon>($"pokemon/{nameOrId.ToLowerInvariant()}", cancellationToken);
    }
        

    public Task<PokemonListResult?> ListAsync(int limit = 20, int offset = 0, CancellationToken cancellationToken = default) =>
        apiClient.GetAsync<PokemonListResult>($"pokemon?limit={limit}&offset={offset}", cancellationToken);

    public Task<Stream?> GetPokemonImageAsync(string url, CancellationToken cancellationToken = default) =>
        apiClient.GetBytesAsync(url, cancellationToken);
}