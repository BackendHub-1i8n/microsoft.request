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

public abstract record PokemonForm(
    string Name,
    string Url
);

public abstract record PokemonMove(MoveInfo Move);
public abstract record MoveInfo(
    string Name,
    string Url
);

public abstract record PokemonSprites(
    string FrontDefault,
    string FrontShiny,
    string FrontFemale,
    string FrontShinyFemale,
    string BackDefault,
    string BackShiny,
    string BackFemale,
    string BackShinyFemale
);

public abstract record PokemonStat(
    int BaseStat,
    int Effort,
    StatInfo Stat
);

public abstract record StatInfo(
    string Name,
    string Url
);

public abstract record PokemonType(
    int Slot,
    TypeInfo Type
);

public abstract record TypeInfo(
    string Name,
    string Url
);

public abstract record PokemonAbility(bool IsHidden, AbilityInfo Ability);
public abstract record AbilityInfo(string Name);