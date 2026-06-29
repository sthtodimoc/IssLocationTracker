using System.Text.Json;
using IssLocationTracker.Models;

namespace IssLocationTracker.Services;

public class IssLocationService
{
    private readonly HttpClient _httpClient = new();

    private const string ApiUrl =
        "https://api.wheretheiss.at/v1/satellites/25544";

    public async Task<IssLocation?> GetCurrentLocationAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiUrl);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IssLocation>(json, options);
        }
        catch
        {
            return null;
        }
    }
}