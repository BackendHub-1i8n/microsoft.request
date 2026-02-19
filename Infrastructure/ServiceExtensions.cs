using Microsoft.Extensions.DependencyInjection;
using microsoft.request.Display;
using microsoft.request.Services;
using microsoft.request.Types;

namespace microsoft.request.Infrastructure;

public static class ServiceExtensions
{
    public static IServiceCollection AddPokemonCli(this IServiceCollection services)
    {
        services.AddHttpClient<IApiClient, ApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("User-Agent", "PokemonCli");
        });

        services.AddScoped<IPokemonService, PokemonService>();
        services.AddSingleton<PokemonRenderer>();
        return services;
    }
}