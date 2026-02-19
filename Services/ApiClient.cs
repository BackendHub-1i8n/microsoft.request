using System.Net.Http.Json;
using System.Text.Json;
using microsoft.request.Types;
using Spectre.Console;

namespace microsoft.request.Services;

public sealed class ApiClient(HttpClient httpClient) : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public async Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                // Ver si PokeAPI nos está bloqueando o dando 404
                AnsiConsole.MarkupLine($"[red]HTTP Error: {response.StatusCode}[/]");
                return default;
            }

            return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        }
        catch (Exception e)
        {
            AnsiConsole.WriteException(e);
            return default;
        }
    }

    public async Task<Stream?> GetBytesAsync(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            var bytes = await httpClient.GetByteArrayAsync(url, cancellationToken);
            return new MemoryStream(bytes);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}