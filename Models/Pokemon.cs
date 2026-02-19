namespace microsoft.request.Types;

public record Pokemon(
    int Id,
    string Name,
    int Weight,
    int Height,
    int BaseExperience,
    IReadOnlyList<PokemonForm> Forms,
    IReadOnlyList<PokemonMove> Moves,
    PokemonSprites Sprites,
    IReadOnlyList<PokemonStat> Stats,
    IReadOnlyList<PokemonType> Types,
    IReadOnlyList<PokemonAbility> Abilities);

public record PokemonForm(
    string Name,
    string Url
);

public record PokemonMove(MoveInfo Move);
public record MoveInfo(
    string Name,
    string Url
);

public record PokemonSprites(
    string FrontDefault,
    string FrontShiny,
    string FrontFemale,
    string FrontShinyFemale,
    string BackDefault,
    string BackShiny,
    string BackFemale,
    string BackShinyFemale
);

public record PokemonStat(
    int BaseStat,
    int Effort,
    StatInfo Stat
);

public record StatInfo(
    string Name,
    string Url
);

public  record PokemonType(
    int Slot,
    TypeInfo Type
);

public record TypeInfo(
    string Name,
    string Url
);

public record PokemonAbility(bool IsHidden, AbilityInfo Ability);
public record AbilityInfo(string Name);