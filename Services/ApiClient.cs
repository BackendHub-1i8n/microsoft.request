using System.Net.Http.Json;
using System.Text.Json;
using microsoft.request.Types;

namespace microsoft.request.Services;

public sealed class ApiClient(HttpClient httpClient) : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);

            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken)
                : default;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error fetching data from {url}: {e.Message}");
            return default;
        }
    }
}