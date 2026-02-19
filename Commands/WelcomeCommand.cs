using microsoft.request.Display;
using Spectre.Console.Cli;

namespace microsoft.request.Commands;

public class WelcomeCommand(PokemonRenderer renderer) : AsyncCommand<WelcomeCommand.Settings>
{
    public class Settings : CommandSettings
    {
    }

    public override Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        renderer.RenderWelcome();
        return Task.FromResult(0);
    }
}