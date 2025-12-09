using System.Text.Json;
using API_Disney.Models;

namespace API_Disney.Services
{
    public class DisneyService
    {
        private readonly HttpClient _http;
        private const string BASE_URL = "https://api.disneyapi.dev/";

        public DisneyService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<DisneyCharacter>> GetAllAsync()
        {
            string url = BASE_URL + "character";

            var json = await _http.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement.GetProperty("data");

            var list = new List<DisneyCharacter>();

            foreach (var item in root.EnumerateArray())
            {
                var character = new DisneyCharacter
                {
                    id = item.GetProperty("_id").GetInt32(),
                    Name = item.GetProperty("name").GetString(),
                    Films = item.GetProperty("films").EnumerateArray().Select(f => f.GetString() ?? "").ToList(),
                    TvShows = item.GetProperty("tvShows").EnumerateArray().Select(t => t.GetString() ?? "").ToList(),
                    Image = item.TryGetProperty("imageUrl", out var img) ? img.GetString() : null
                };

                list.Add(character);
            }

            return list;
        }

        public async Task<DisneyCharacter?> GetByIdAsync(int id)
        {
            string url = BASE_URL + $"character/{id}";
            var json = await _http.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);

            // Validamos que "data" exista y sea objeto
            if (!doc.RootElement.TryGetProperty("data", out var item) || item.ValueKind != JsonValueKind.Object)
                return null;

            return new DisneyCharacter
            {
                id = item.GetProperty("_id").GetInt32(),
                Name = item.GetProperty("name").GetString(),

                Films = item.TryGetProperty("films", out var films) && films.ValueKind == JsonValueKind.Array
                    ? films.EnumerateArray().Select(f => f.GetString() ?? "").ToList()
                    : new List<string>(),

                TvShows = item.TryGetProperty("tvShows", out var shows) && shows.ValueKind == JsonValueKind.Array
                    ? shows.EnumerateArray().Select(t => t.GetString() ?? "").ToList()
                    : new List<string>(),

                Image = item.TryGetProperty("imageUrl", out var img) ? img.GetString() : null
            };
        }


    }
}
