using System.ComponentModel;
using microsoft.request.Display;
using microsoft.request.Types;
using Spectre.Console;
using Spectre.Console.Cli;

namespace microsoft.request.Commands;

public abstract class GetPokemonCommand(IPokemonService service, PokemonRenderer pokemonRenderer)
    : AsyncCommand<GetPokemonCommand.Settings>
{

    public abstract class Settings : CommandSettings
    {
        [CommandArgument(0, "<name|id>")]
        [Description("The name of the pokemon.")]
        public string NameOrId { get; init; } = string.Empty;
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        Pokemon? pokemon = null;
        
        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync($"Searching for pokemon '{settings.NameOrId}'...", async _ =>
            {
                pokemon = await service.GetPokemonAsync(settings.NameOrId, cancellationToken);
            });
        if (pokemon is null)
        {
            pokemonRenderer.RenderError($"Pokemon with name or id '{settings.NameOrId}' not found.");
            return -1;
        }
        pokemonRenderer.RenderPokemon(pokemon);
        return 0;
    }
}