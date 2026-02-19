using System.ComponentModel;
using microsoft.request.Display;
using microsoft.request.Types;
using Spectre.Console;
using Spectre.Console.Cli;

namespace microsoft.request.Commands;

public abstract class SearchCommand(IPokemonService service, PokemonRenderer renderer): AsyncCommand<SearchCommand.Settings>
{
    public abstract class Settings: CommandSettings
    {
        [CommandOption("-l|--limit <limit>")]
        [DefaultValue(20)]
        [Description("The number of pokemon to return.")]
        public int Limit { get; init; } = 20;
        
        [CommandOption("-o|--offset <offset>")]
        [DefaultValue(0)]
        [Description("The number of pokemon to skip before starting to collect the result set.")]
        public int Offset { get; init; } = 0;
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings,
        CancellationToken cancellationToken)
    {
        Models.PokemonListResult? result = null;

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.BouncingBar)
            .StartAsync("Searching for pokemon...",
                async _ => { result = await service.ListAsync(settings.Limit, settings.Offset); });
        if (result is null || result.Results.Count == 0)
        {
            renderer.RenderError("No pokemon found.");
            return -1;
        }
        
        renderer.RenderList(result);
        return 0;
    }
}