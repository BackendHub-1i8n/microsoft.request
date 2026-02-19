using Microsoft.Extensions.DependencyInjection;
using microsoft.request.Commands;
using microsoft.request.Display;
using microsoft.request.Infrastructure;
using microsoft.request.Services;
using microsoft.request.Types;
using Spectre.Console.Cli;

var services = new ServiceCollection();
//services.AddPokemonCli();
services.AddScoped<IPokemonService, PokemonService>();
services.AddSingleton<PokemonRenderer>();

var registrar = new TypeRegistrar(services);
var app = new CommandApp(registrar);

app.Configure(config =>
{
    config.SetApplicationName("PokemonCli");
    config.AddCommand<GetPokemonCommand>("get")
        .WithDescription("Gets a pokemon for the specified pokemon.")
        .WithExample("get", "pikachu");
    config.AddCommand<ListMovesCommand>("moves")
        .WithDescription("Lists the moves of a pokemon.")
        .WithExample("moves", "pikachu");
    config.AddCommand<SearchCommand>("search")
        .WithDescription("Searches a pokemon for the specified pokemon.")
        .WithExample("search", "--limit", "10", "--offset", "0");
});

return app.RunAsync(args).Result;