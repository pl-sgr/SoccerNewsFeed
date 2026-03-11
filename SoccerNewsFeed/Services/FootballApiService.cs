using System.Text.Json;
using System.Text.Json.Serialization;
using SoccerNewsFeed.DTOs.FootballApi;


namespace SoccerNewsFeed.Services;


public class FootballApiService(IHttpClientFactory httpClientFactory)
{
    private const string BundesligaId = "2002";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public async Task<List<MatchDto>> GetBundesligaMatchesAsync()
    {
        var client = httpClientFactory.CreateClient("FootballApi");
        var response = await client.GetAsync($"competitions/{BundesligaId}/matches?status=SCHEDULED");
        response.EnsureSuccessStatusCode();
        var stream = await response.Content.ReadAsStreamAsync();
        var result = await JsonSerializer.DeserializeAsync<MatchesResponseDto>(stream, JsonOptions);
        return result?.Matches ?? [];

    }
    
}