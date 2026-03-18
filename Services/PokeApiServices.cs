using ActividadAutonoma.Models;
using Newtonsoft.Json;

namespace ActividadAutonoma.Services
{
    public class PokeApiServices
    {
        private readonly HttpClient _httpClient;

        public PokeApiServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ListaOriginal> GetPokemonListAsync(int offset, int limit)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?offset={offset}&limit={limit}");
            return JsonConvert.DeserializeObject<ListaOriginal>(response) ?? new ListaOriginal { Results = new List<PokemonSummary>() };
        }

        public async Task<PokemonDetail> GetPokemonDetailAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{id}");
                var pokemonDetail = JsonConvert.DeserializeObject<PokemonDetail>(response);

                
                if (pokemonDetail != null && pokemonDetail.Sprites != null)
                {
                    
                    pokemonDetail.Sprites.Other ??= new OtherSprites();

                    
                    pokemonDetail.Sprites.Other.OfficialArtwork ??= new OfficialArtwork();
                }

                return pokemonDetail ?? new PokemonDetail();
            }
            catch (Exception ex)
            {
               
                return new PokemonDetail();
            }
        }

        public async Task<int> GetTotalPokemonCountAsync()
        {
            var response = await _httpClient.GetStringAsync("https://pokeapi.co/api/v2/pokemon?limit=1");
            var data = JsonConvert.DeserializeObject<dynamic>(response);
            return (int)data.count;
        }
    }
}