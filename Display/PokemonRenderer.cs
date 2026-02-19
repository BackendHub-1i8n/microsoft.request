using System.Runtime.InteropServices.JavaScript;
using microsoft.request.Models;
using microsoft.request.Types;

namespace microsoft.request.Display;

using Spectre.Console;

public sealed class PokemonRenderer
{
    public void RenderPokemon(Pokemon pokemon)
    {
        var panel = new Panel(BuilderPokemonTable(pokemon))
        {
            Header = new PanelHeader($"[bold yellow]#{pokemon.Id} {pokemon.Name.ToUpper()}[/]"),
            Border = BoxBorder.Rounded,
            Padding = new Padding(2, 0)
        };
        
        AnsiConsole.Write(panel);
    }

    public void RenderMoves(Pokemon pokemon)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]#[/]")
            .AddColumn("[bold]Move[/]");
        var moves = pokemon.Moves.Take(20).ToList();
        for (int i = 0; i < moves.Count; i++)
        {
            table.AddRow($"[dim]{i + 1}[/]", moves[i].Move.Name.Replace("-", " ").ToUpper());
        }
        
        AnsiConsole.Write(new Panel(table)
        {
            Header = new PanelHeader($"[bold cyan]Moves for {pokemon.Name.ToUpper()} (First 20)[/]"),
            Border = BoxBorder.Rounded,
        });
    }

    public void RenderList(PokemonListResult listResult)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("[bold]Name[/]")
            .AddColumn("[bold]Url[/]");
        
        foreach (var pokemon in listResult.Results)
            table.AddRow(pokemon.Name, $"[dim]{pokemon.Url}[/]");
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[red bold]Total Pokemon:[/] {listResult.Count}");
    }
    
    public void RenderError(string message)
    {
        AnsiConsole.MarkupLine($"[red bold]✗ {message}[/]");
    }

    private static Table BuilderPokemonTable(Pokemon pokemon)
    {
        var table = new Table().HideHeaders().Border(TableBorder.Double).RoundedBorder();
        
        table.AddColumn("Key").AddColumn("Value");

        table.AddRow("[bold]Types[/]", string.Join(", ", pokemon.Types.Select(type => TypeBadge(type.Type.Name))));
        table.AddRow($"[bold]Height[/]", $"{pokemon.Height / 10.0:F1} m");
        table.AddRow($"[bold]Weight[/]", $"{pokemon.Weight / 10.0:F1} kg");
        table.AddRow($"[bold]Base Experience[/]", pokemon.BaseExperience.ToString());
        table.AddRow($"[bold]Stats[/]", FormatAbilities(pokemon.Abilities));
        table.AddRow("[bold]Moves[/]", string.Join(", ", pokemon.Moves.Select(move => move.Move.Name)));
        table.AddRow("", "");
        table.AddRow("[bold]Stats[/]", "");
        foreach (var stat in pokemon.Stats)
        {
            table.AddRow($"[dim]{stat.Stat.Name, -15}[/]", StatBar(stat.BaseStat));
        }
        table.AddRow("", "");
        table.AddRow("[bold]Sprites[/]", "");
        foreach (var sprite in new[] { pokemon.Sprites.FrontDefault, pokemon.Sprites.FrontShiny, pokemon.Sprites.BackDefault, pokemon.Sprites.BackShiny })
        {
            if (!string.IsNullOrEmpty(sprite))
            {
                table.AddRow("", $"[link={sprite}][blue underline]View Sprite[/][/]");
            }
        }
            
        return table;
    }
    
    private static string FormatAbilities(IReadOnlyList<PokemonAbility> abilities) =>
        string.Join(", ", abilities.Select(ability => ability.IsHidden ? $"[dim italic]{ability.Ability.Name} (Hidden)[/]" : ability.Ability.Name));

    private static string TypeBadge(string type) => type switch
    {
        "normal" => "[white on grey] Normal [/]",
        "fire" => "[white on red] Fire [/]",
        "water" => "[white on blue] Water [/]",
        "electric" => "[black on yellow] Electric [/]",
        "grass" => "[white on green] Grass [/]",
        "ice" => "[black on cyan] Ice [/]",
        "fighting" => "[white on darkred] Fighting [/]",
        "poison" => "[white on purple] Poison [/]",
        "ground" => "[white on brown] Ground [/]",
        "flying" => "[white on lightblue] Flying [/]",
        "psychic" => "[white on magenta] Psychic [/]",
        "bug" => "[white on olive] Bug [/]",
        "rock" => "[white on darkgrey] Rock [/]",
        "ghost" => "[white on indigo] Ghost [/]",
        "dragon" => "[white on darkblue] Dragon [/]",
        "dark" => "[white on black] Dark [/]",
        "steel" => "[white on silver] Steel [/]",
        "fairy" => "[black on pink] Fairy [/]",
        _ => $"[grey] {type} [/]"
    };

    private static string StatBar(int stat)
    {
        var filled = (int)Math.Round(stat / 255.0 * 20);
        var bar = new string('█', filled) + new string('░', 20 - filled);
        var color = stat switch{>= 100 => "green", >= 50 => "yellow", _ => "red"};
        return $"[{color}]{bar}[/] {stat, 3}";
    }
}