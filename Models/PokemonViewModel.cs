using Newtonsoft.Json;

namespace MiProyectoMvc.Models;

public class PokemonPageViewModel
{
    public string SearchTerm { get; set; } = "pikachu";
    public PokemonCardViewModel? FeaturedPokemon { get; set; }
    public List<PokemonListItemViewModel> Pokemons { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

public class PokemonCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int Height { get; set; }
    public int Weight { get; set; }
    public int BaseExperience { get; set; }
    public List<string> Types { get; set; } = [];
    public List<string> Abilities { get; set; } = [];
}

public class PokemonListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

public class PokemonApiListResponse
{
    [JsonProperty("results")]
    public List<PokemonApiListItem> Results { get; set; } = [];
}

public class PokemonApiListItem
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;
}

public class PokemonApiDetailResponse
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("height")]
    public int Height { get; set; }

    [JsonProperty("weight")]
    public int Weight { get; set; }

    [JsonProperty("base_experience")]
    public int BaseExperience { get; set; }

    [JsonProperty("types")]
    public List<PokemonApiTypeSlot> Types { get; set; } = [];

    [JsonProperty("abilities")]
    public List<PokemonApiAbilitySlot> Abilities { get; set; } = [];

    [JsonProperty("sprites")]
    public PokemonApiSprites Sprites { get; set; } = new();
}

public class PokemonApiTypeSlot
{
    [JsonProperty("type")]
    public PokemonApiNamedResource Type { get; set; } = new();
}

public class PokemonApiAbilitySlot
{
    [JsonProperty("ability")]
    public PokemonApiNamedResource Ability { get; set; } = new();
}

public class PokemonApiNamedResource
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonApiSprites
{
    [JsonProperty("other")]
    public PokemonApiOtherSprites Other { get; set; } = new();
}

public class PokemonApiOtherSprites
{
    [JsonProperty("official-artwork")]
    public PokemonApiOfficialArtwork OfficialArtwork { get; set; } = new();
}

public class PokemonApiOfficialArtwork
{
    [JsonProperty("front_default")]
    public string? FrontDefault { get; set; }
}
