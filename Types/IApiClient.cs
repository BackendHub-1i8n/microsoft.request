namespace microsoft.request.Types;

public interface IApiClient
{
    Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken = default);
    Task<Stream?> GetBytesAsync(string url, CancellationToken cancellationToken = default);
}