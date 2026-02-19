using microsoft.request.Models;
using microsoft.request.Types;
using Spectre.Console;
using Spectre.Console.Rendering;
using Color = Spectre.Console.Color;

namespace microsoft.request.Display;

public sealed class PokemonRenderer
{
    // ── Paleta neon / cyberpunk ──────────────────────────────────────────────
    private const string Cyan    = "#00f5ff";
    private const string Magenta = "#ff00ff";
    private const string Purple  = "#9d00ff";
    private const string Yellow  = "#f5e642";
    private const string Pink    = "#ff2d78";
    private const string Green   = "#00ff9f";
    private const string Dim     = "#9292F6";
    
    public void RenderWelcome()
    {
        AnsiConsole.Clear();

        // ── Columna izquierda: Logo + subtítulo ───────────────────────────────
        var logo = new[]
        {
            @"██████╗  ██████╗ ██╗  ██╗███████╗██████╗ ███████╗██╗  ██╗",
            @"██╔══██╗██╔═══██╗██║ ██╔╝██╔════╝██╔══██╗██╔════╝╚██╗██╔╝",
            @"██████╔╝██║   ██║█████╔╝ █████╗  ██║  ██║█████╗   ╚███╔╝ ",
            @"██╔═══╝ ██║   ██║██╔═██╗ ██╔══╝  ██║  ██║██╔══╝   ██╔██╗ ",
            @"██║     ╚██████╔╝██║  ██╗███████╗██████╔╝███████╗██╔╝ ██╗",
            @"╚═╝      ╚═════╝ ╚═╝  ╚═╝╚══════╝╚═════╝ ╚══════╝╚═╝  ╚═╝",
            @"                                  ",
            @"██████╗  █████╗  ██████╗",
            @"██╔══██╗██╔══██╗██╔════╝",
            @"██║  ██║███████║██║  ███╗",
            @"██║  ██║██╔══██║██║   ██║",
            @"██████╔╝██║  ██║╚██████╔╝",
            @"╚═════╝ ╚═╝  ╚═╝ ╚═════╝ ",
        };

        var logoLines = logo.Select((line, i) =>
        {
            float t   = (float)i / (logo.Length - 1);
            var   hex = InterpolateHex(Cyan, Purple, t);
            return $"[bold {hex}]{Markup.Escape(line)}[/]";
        });

        var subtitle = BuildGradientText("◈  TERMINAL POKÉDEX  v1.0  ◈", Magenta, Yellow);

        // Logo + regla + subtítulo apilados verticalmente
        var leftLayout = new Table()
            .HideHeaders()
            .Border(TableBorder.None)
            .AddColumn(new TableColumn("").Centered());

        leftLayout.AddRow(new Markup(string.Join("\n", logoLines)));
        leftLayout.AddRow(new Rule() { Style = Style.Parse(Dim) });
        leftLayout.AddRow(new Markup(subtitle).Centered());
        leftLayout.AddRow(new Markup($"[{Dim}]Powered by PokéAPI · .NET 8[/]").Centered());

        var leftPanel = new Panel(new Padder(leftLayout, new Padding(1, 1)))
        {
            Border      = BoxBorder.Heavy,
            BorderStyle = new Style(Color.FromHex(Cyan)),
            Header      = new PanelHeader(
                $"[bold {Yellow}] ◈ POKÉDEX CLI ◈ [/]",
                Justify.Center
            ),
        };

        // ── Columna derecha: Comandos + Ejemplos ──────────────────────────────
        var commandsTable = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(new Style(Color.FromHex(Purple)))
            .AddColumn(new TableColumn(BuildGradientText("COMMAND", Cyan, Purple)).Centered())
            .AddColumn(new TableColumn(BuildGradientText("ARGS", Purple, Magenta)).Centered())
            .AddColumn(new TableColumn(BuildGradientText("DESCRIPTION", Magenta, Pink)).Centered());

        commandsTable.AddRow(
            $"[bold {Green}]get[/]",
            $"[{Yellow}]<name|id>[/]",
            $"[{Dim}]Full Pokémon profile[/]"
        );
        commandsTable.AddRow(
            $"[bold {Green}]moves[/]",
            $"[{Yellow}]<name|id>[/]",
            $"[{Dim}]Moveset (first 20)[/]"
        );
        commandsTable.AddRow(
            $"[bold {Green}]search[/]",
            $"[{Yellow}]--limit <n> --offset <n>[/]",
            $"[{Dim}]Browse the database[/]"
        );

        var examples = new[]
        {
            ($"[bold {Green}]get[/]",    $"[{Yellow}]pikachu[/]",    $"[{Dim}]View Pikachu's stats[/]"),
            ($"[bold {Green}]get[/]",    $"[{Yellow}]150[/]",        $"[{Dim}]View Mewtwo by ID[/]"),
            ($"[bold {Green}]moves[/]",  $"[{Yellow}]charizard[/]",  $"[{Dim}]Charizard's moveset[/]"),
            ($"[bold {Green}]search[/]", $"[{Yellow}]--limit 10[/]", $"[{Dim}]First 10 Pokémon[/]"),
        };

        var examplesTable = new Table()
            .Border(TableBorder.Minimal)
            .BorderStyle(new Style(Color.FromHex(Dim)))
            .AddColumn(new TableColumn($"[{Dim}]CMD[/]"))
            .AddColumn(new TableColumn($"[{Dim}]ARG[/]"))
            .AddColumn(new TableColumn($"[{Dim}]RESULT[/]"));

        foreach (var (cmd, arg, desc) in examples)
            examplesTable.AddRow(
                new Markup($"[{Dim}]$[/] [bold {Cyan}]dotnet run --[/] {cmd}"),
                new Markup(arg),
                new Markup(desc)
            );

        // Comandos + ejemplos apilados verticalmente en el lado derecho
        var rightLayout = new Table()
            .HideHeaders()
            .Border(TableBorder.None)
            .AddColumn(new TableColumn(""));

        rightLayout.AddRow(
            new Panel(commandsTable)
            {
                Border      = BoxBorder.Heavy,
                BorderStyle = new Style(Color.FromHex(Purple)),
                Header      = new PanelHeader(
                    $"[bold {Yellow}] ⚡ AVAILABLE COMMANDS ⚡ [/]",
                    Justify.Center
                ),
                Padding = new Padding(1, 0),
            }
        );

        rightLayout.AddRow(
            new Panel(examplesTable)
            {
                Border      = BoxBorder.Rounded,
                BorderStyle = new Style(Color.FromHex(Dim)),
                Header      = new PanelHeader(
                    $"[{Dim}] USAGE EXAMPLES [/]",
                    Justify.Center
                ),
                Padding = new Padding(1, 0),
            }
        );

        var rightPanel = new Panel(new Padder(rightLayout, new Padding(1, 0)))
        {
            Border      = BoxBorder.Heavy,
            BorderStyle = new Style(Color.FromHex(Magenta)),
            Header      = new PanelHeader(
                $"[bold {Magenta}] COMMAND CENTER [/]",
                Justify.Center
            ),
        };

        // ── Grid de dos columnas ──────────────────────────────────────────────
        var grid = new Grid()
            .AddColumn(new GridColumn().PadRight(1))   // izquierda — logo
            .AddColumn(new GridColumn().PadLeft(1));   // derecha  — comandos

        grid.AddRow(leftPanel, rightPanel);

        AnsiConsole.Write(
            new Panel(new Padder(grid, new Padding(1, 1)))
            {
                Border      = BoxBorder.Double,
                BorderStyle = new Style(Color.FromHex(Purple)),
                Header      = new PanelHeader(
                    BuildGradientText("  ◈  WELCOME TO POKÉDEX CLI  ◈  ", Cyan, Magenta),
                    Justify.Center
                ),
            }
        );

        AnsiConsole.WriteLine();
    }

    private static string InterpolateHex(string fromHex, string toHex, float t)
    {
        var (r1, g1, b1) = ParseHex(fromHex);
        var (r2, g2, b2) = ParseHex(toHex);
        int r = (int)(r1 + (r2 - r1) * t);
        int g = (int)(g1 + (g2 - g1) * t);
        int b = (int)(b1 + (b2 - b1) * t);
        return $"#{r:X2}{g:X2}{b:X2}";
    }

    public void RenderPokemon(Pokemon pokemon, IPokemonService service )
    {
        RenderHeader(pokemon);

        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow(BuildInfoTable(pokemon), BuildStatsTable(pokemon));

        AnsiConsole.Write(
            new Panel(grid)
            {
                Border = BoxBorder.Double,
                BorderStyle = new Style(Color.FromHex(Purple)),
                Padding = new Padding(1, 0),
            }
        );

        RenderSprites(pokemon, service);
        RenderFooterLine();
    }

    public void RenderMoves(Pokemon pokemon)
    {
        RenderGradientTitle($"⚡ MOVESET — {pokemon.Name.ToUpper()} ⚡");

        var moves = pokemon.Moves.Take(20).ToList();
        var half  = (int)Math.Ceiling(moves.Count / 2.0);

        var left  = BuildMoveColumn(moves[..half],  1);
        var right = BuildMoveColumn(moves[half..], half + 1);

        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow(left, right);

        AnsiConsole.Write(
            new Panel(grid)
            {
                Border = BoxBorder.Heavy,
                BorderStyle = new Style(Color.FromHex(Cyan)),
                Header = new PanelHeader(
                    $"[bold {Cyan}] {moves.Count} MOVES LOADED [/]",
                    Justify.Center
                ),
            }
        );
    }

    public void RenderList(PokemonListResult listResult)
    {
        RenderGradientTitle("◈ POKÉDEX DATABASE ◈");

        var table = new Table()
            .Border(TableBorder.Minimal)
            .BorderStyle(new Style(Color.FromHex(Purple)))
            .AddColumn(new TableColumn($"[bold {Cyan}]  IDX[/]").RightAligned())
            .AddColumn(new TableColumn($"[bold {Magenta}]NAME[/]"))
            .AddColumn(new TableColumn($"[bold {Dim}]ENDPOINT[/]"));

        var entries = listResult.Results.ToList();
        for (int i = 0; i < entries.Count; i++)
        {
            var nameColor = (i % 3) switch
            {
                0 => Cyan,
                1 => Green,
                _ => Pink,
            };
            table.AddRow(
                $"[{Dim}]{i + 1,3}[/]",
                $"[bold {nameColor}]{entries[i].Name.ToUpper()}[/]",
                $"[{Dim}]{entries[i].Url}[/]"
            );
        }

        AnsiConsole.Write(table);

        RenderGlowLine($"TOTAL IN DATABASE: {listResult.Count}", Yellow);
    }

    public void RenderError(string message)
    {
        AnsiConsole.Write(
            new Panel($"[bold {Pink}]✗  {message}[/]")
            {
                Border = BoxBorder.Heavy,
                BorderStyle = new Style(Color.FromHex(Pink)),
                Header = new PanelHeader($"[bold {Pink}] ERROR [/]", Justify.Center),
            }
        );
    }

    private static void RenderHeader(Pokemon pokemon)
    {
        var nameText    = pokemon.Name.ToUpper();
        var gradientName = BuildGradientText(nameText, "#00f5ff", "#ff00ff");

        var header = new Markup(
            $"[bold {Yellow}]#{pokemon.Id:D4}[/]  {gradientName}  " +
            $"[bold {Dim}]///[/]  [{Cyan}]{FormatTypes(pokemon)}[/]"
        );

        AnsiConsole.Write(
            new Panel(new Padder(header, new Padding(2, 0)))
            {
                Border    = BoxBorder.Heavy,
                BorderStyle = new Style(Color.FromHex(Cyan)),
            }
        );
    }

    private static Table BuildInfoTable(Pokemon pokemon)
    {
        var t = new Table()
            .HideHeaders()
            .Border(TableBorder.None)
            .AddColumn("k")
            .AddColumn("v");

        Row(t, "HEIGHT",      $"[{Green}]{pokemon.Height / 10.0:F1} m[/]");
        Row(t, "WEIGHT",      $"[{Green}]{pokemon.Weight / 10.0:F1} kg[/]");
        Row(t, "EXP BASE",   $"[{Yellow}]{pokemon.BaseExperience}[/]");
        Row(t, "ABILITIES",   FormatAbilities(pokemon.Abilities));
        Row(t, "TYPES",       FormatTypes(pokemon));
        t.AddEmptyRow();
        Row(t, "MOVES",       $"[{Dim}]{pokemon.Moves.Count} total[/]");

        return t;

        static void Row(Table tbl, string key, string val)
            => tbl.AddRow($"[{Dim}]{key,-12}[/]", val);
    }

    private static Table BuildStatsTable(Pokemon pokemon)
    {
        var t = new Table()
            .HideHeaders()
            .Border(TableBorder.None)
            .AddColumn("k")
            .AddColumn("v");

        t.AddRow($"[bold {Magenta}]STATS[/]", "");
        t.AddEmptyRow();

        foreach (var s in pokemon.Stats)
        {
            var label = s.Stat.Name.Replace("-", " ").ToUpper();
            t.AddRow(
                $"[{Dim}]{label,-15}[/]",
                NeonStatBar(s.BaseStat)
            );
        }

        return t;
    }

    private static void RenderSprites(Pokemon pokemon, IPokemonService service)
    {
        var sprites = new[]
        {
            ("FRONT DEFAULT", pokemon.Sprites.FrontDefault),
            ("FRONT SHINY",   pokemon.Sprites.FrontShiny),
            ("BACK DEFAULT",  pokemon.Sprites.BackDefault),
            ("BACK SHINY",    pokemon.Sprites.BackShiny),
        };

        var grid = new Grid();
        grid.AddColumn().AddColumn().AddColumn().AddColumn();
        var images = new List<IRenderable>();

        foreach (var (label, url) in sprites)
        {
            if (string.IsNullOrEmpty(url)) continue;
            
            var stream = service.GetPokemonImageAsync(url).GetAwaiter().GetResult();
            IRenderable preview = stream is not null
                ? new Panel(new CanvasImage(stream)
                    .MaxWidth(40)
                    .PixelWidth(1)
                    .BicubicResampler())
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.FromHex(Cyan)),
                    Header = new PanelHeader($"[{Green}] {label} [/]", Justify.Center),
                }
                    
                : new Markup($"[dim italic {Pink}]Image not available[/]");
            
            images.Add(preview);
        }
        
        grid.AddRow(images.ToArray());
        AnsiConsole.Write(
            new Panel(grid)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.FromHex(Dim)),
                Header = new PanelHeader($"[{Dim}] SPRITES [/]", Justify.Center),
                Padding = new Padding(2, 0),
            }
        );
        
    }

    private static Table BuildMoveColumn(List<PokemonMove> moves, int startIndex)
    {
        var t = new Table()
            .HideHeaders()
            .Border(TableBorder.None)
            .AddColumn("n")
            .AddColumn("m");

        for (int i = 0; i < moves.Count; i++)
        {
            var color = (i % 2 == 0) ? Cyan : Green;
            t.AddRow(
                $"[{Dim}]{startIndex + i,2}.[/]",
                $"[{color}]{moves[i].Move.Name.Replace("-", " ").ToUpper()}[/]"
            );
        }

        return t;
    }

    private static void RenderGradientTitle(string text)
    {
        var gradient = BuildGradientText(text, "#00f5ff", "#9d00ff");
        AnsiConsole.Write(new Rule(gradient)
        {
            Style = Style.Parse($"bold {Purple}"),
        });
    }

    private static void RenderFooterLine()
        => AnsiConsole.Write(new Rule($"[{Dim}]// END OF RECORD //[/]")
        {
            Style = Style.Parse($"{Dim}"),
        });

    private static void RenderGlowLine(string text, string color)
        => AnsiConsole.MarkupLine($"\n[bold {color}] ◈  {text}  ◈ [/]\n");

    private static string BuildGradientText(string text, string fromHex, string toHex)
    {
        if (text.Length == 0) return text;

        var (r1, g1, b1) = ParseHex(fromHex);
        var (r2, g2, b2) = ParseHex(toHex);

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            float t   = text.Length == 1 ? 0f : (float)i / (text.Length - 1);
            int   r   = (int)(r1 + (r2 - r1) * t);
            int   g   = (int)(g1 + (g2 - g1) * t);
            int   b   = (int)(b1 + (b2 - b1) * t);
            string hex = $"#{r:X2}{g:X2}{b:X2}";

            var ch = text[i];
            if (ch == ' ')
                sb.Append(' ');
            else
                sb.Append($"[bold {hex}]{Markup.Escape(ch.ToString())}[/]");
        }

        return sb.ToString();
    }

    private static (int r, int g, int b) ParseHex(string hex)
    {
        hex = hex.TrimStart('#');
        return (
            Convert.ToInt32(hex[..2], 16),
            Convert.ToInt32(hex[2..4], 16),
            Convert.ToInt32(hex[4..6], 16)
        );
    }

    private static string NeonStatBar(int stat)
    {
        var filled = (int)Math.Round(stat / 255.0 * 18);
        var empty  = 18 - filled;

        string barColor = stat switch
        {
            >= 120 => Green,
            >= 70  => Cyan,
            >= 40  => Yellow,
            _      => Pink,
        };

        var bar = $"[{barColor}]{"█".PadRight(filled, '█').PadRight(18, '░')}[/]";
        return $"[{Dim}][/] {bar} [{Dim}][/] [{Yellow}]{stat,3}[/]";
    }

    private static string FormatTypes(Pokemon pokemon)
        => string.Join($"[{Dim}] / [/]", pokemon.Types.Select(t => TypeBadge(t.Type.Name)));

    private static string FormatAbilities(IReadOnlyList<PokemonAbility> abilities)
        => string.Join($"[{Dim}], [/]", abilities.Select(a =>
            a.IsHidden
                ? $"[dim italic {Purple}]{a.Ability.Name}★[/]"
                : $"[{Cyan}]{a.Ability.Name}[/]"));

    private static string TypeBadge(string type) => type switch
    {
        "normal"   => $"[bold white on grey35] NORMAL [/]",
        "fire"     => $"[bold white on #b22222] FIRE [/]",
        "water"    => $"[bold white on #1560bd] WATER [/]",
        "electric" => $"[bold black on #f5e642] ELECTRIC [/]",
        "grass"    => $"[bold black on #228b22] GRASS [/]",
        "ice"      => $"[bold black on #00f5ff] ICE [/]",
        "fighting" => $"[bold white on #8b0000] FIGHTING [/]",
        "poison"   => $"[bold white on #800080] POISON [/]",
        "ground"   => $"[bold white on #8b4513] GROUND [/]",
        "flying"   => $"[bold white on #4169e1] FLYING [/]",
        "psychic"  => $"[bold white on #ff1493] PSYCHIC [/]",
        "bug"      => $"[bold white on #556b2f] BUG [/]",
        "rock"     => $"[bold white on #696969] ROCK [/]",
        "ghost"    => $"[bold white on #483d8b] GHOST [/]",
        "dragon"   => $"[bold white on #00008b] DRAGON [/]",
        "dark"     => $"[bold white on #1a1a1a] DARK [/]",
        "steel"    => $"[bold black on #b0c4de] STEEL [/]",
        "fairy"    => $"[bold black on #ff69b4] FAIRY [/]",
        _          => $"[bold {Dim}] {type.ToUpper()} [/]",
    };
}