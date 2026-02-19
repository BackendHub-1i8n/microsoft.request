using System.ComponentModel;
using microsoft.request.Display;
using microsoft.request.Types;
using Spectre.Console;
using Spectre.Console.Cli;

namespace microsoft.request.Commands;

public abstract class ListMovesCommand(IPokemonService service, PokemonRenderer renderer): AsyncCommand<ListMovesCommand.Settings>
{
    public abstract class Settings : CommandSettings
    {
        [CommandArgument(0, "<name|id>")]
        [Description("Name or Id of the pokemon")]
        public string NameOrId { get; init; } = string.Empty;
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        Types.Pokemon? pokemon = null;
        
        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .StartAsync("Loading moves...", async _ =>
            {
                pokemon = await service.GetPokemonAsync(settings.NameOrId, cancellationToken);
            });
        if (pokemon is null)
        {
            renderer.RenderError($"Pokemon with name or id '{settings.NameOrId}' not found.");
            return -1;
        }
        renderer.RenderMoves(pokemon);
        return 0;
    }
}