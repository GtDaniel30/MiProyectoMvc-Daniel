using MiProyectoMvc.Models;
using Newtonsoft.Json;

namespace MiProyectoMvc.Services;

public class PokemonService
{
    private const string BaseUrl = "https://pokeapi.co/api/v2/pokemon";
    private readonly HttpClient _httpClient;

    public PokemonService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PokemonPageViewModel> GetPokedexAsync(string? searchTerm = null)
    {
        var normalizedSearch = string.IsNullOrWhiteSpace(searchTerm)
            ? "pikachu"
            : searchTerm.Trim().ToLowerInvariant();

        var listTask = _httpClient.GetStringAsync($"{BaseUrl}?limit=12");
        var featuredTask = _httpClient.GetStringAsync($"{BaseUrl}/{normalizedSearch}");

        try
        {
            await Task.WhenAll(listTask, featuredTask);
        }
        catch (HttpRequestException)
        {
            var fallbackList = await listTask;

            return new PokemonPageViewModel
            {
                SearchTerm = normalizedSearch,
                Pokemons = MapPokemonList(fallbackList),
                ErrorMessage = "No hemos encontrado ese Pokemon en la PokeAPI. Prueba con otro nombre, por ejemplo: ditto, eevee o charizard."
            };
        }

        return new PokemonPageViewModel
        {
            SearchTerm = normalizedSearch,
            Pokemons = MapPokemonList(await listTask),
            FeaturedPokemon = MapFeaturedPokemon(await featuredTask)
        };
    }

    private static List<PokemonListItemViewModel> MapPokemonList(string json)
    {
        var response = JsonConvert.DeserializeObject<PokemonApiListResponse>(json) ?? new PokemonApiListResponse();

        return response.Results
            .Select(pokemon => new PokemonListItemViewModel
            {
                Id = ExtractPokemonId(pokemon.Url),
                Name = Capitalize(pokemon.Name),
                ImageUrl = BuildArtworkUrl(ExtractPokemonId(pokemon.Url))
            })
            .ToList();
    }

    private static PokemonCardViewModel? MapFeaturedPokemon(string json)
    {
        var pokemon = JsonConvert.DeserializeObject<PokemonApiDetailResponse>(json);
        if (pokemon is null)
        {
            return null;
        }

        return new PokemonCardViewModel
        {
            Id = pokemon.Id,
            Name = Capitalize(pokemon.Name),
            ImageUrl = pokemon.Sprites.Other.OfficialArtwork.FrontDefault ?? BuildArtworkUrl(pokemon.Id),
            Height = pokemon.Height,
            Weight = pokemon.Weight,
            BaseExperience = pokemon.BaseExperience,
            Types = pokemon.Types.Select(type => Capitalize(type.Type.Name)).ToList(),
            Abilities = pokemon.Abilities.Select(ability => Capitalize(ability.Ability.Name)).ToList()
        };
    }

    private static int ExtractPokemonId(string url)
    {
        var segments = url.TrimEnd('/').Split('/');
        return int.TryParse(segments[^1], out var id) ? id : 0;
    }

    private static string BuildArtworkUrl(int id)
    {
        return $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png";
    }

    private static string Capitalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return char.ToUpperInvariant(value[0]) + value[1..];
    }
}
