using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Worker.Settings;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GuiaSimRacing.Worker.Api;

/// <summary>Chamadas à API do Guia Sim Racing: os mesmos endpoints que o admin usa, com a chave da coleta.</summary>
public class GuiaApiClient
{
    private static readonly JsonSerializerOptions JSON_OPTIONS = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;

    public GuiaApiClient(HttpClient httpClient, IOptions<CollectionSettings> settings)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(settings.Value.ApiUrl);
        _httpClient.DefaultRequestHeaders.Add("X-Api-Key", settings.Value.ApiKey);
    }

    public async Task<List<ResponseListingJson>> GetActiveListings(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("/api/v1/listings", cancellationToken);

        // Toda rodada começa por aqui, então é onde a chave errada aparece.
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new HttpRequestException(
                "A API recusou a chave da coleta. Configure a mesma Collection:ApiKey na API e no worker (veja o README).",
                null, response.StatusCode);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<ResponseListingJson>>(JSON_OPTIONS, cancellationToken) ?? [];
    }

    public Task AddPrice(Guid listingId, RequestPriceJson request, CancellationToken cancellationToken) =>
        Post($"/api/v1/listings/{listingId}/prices", request, cancellationToken);

    public Task RegisterError(Guid listingId, string message, CancellationToken cancellationToken) =>
        Post($"/api/v1/listings/{listingId}/collection-errors", new RequestCollectionErrorJson { Message = message }, cancellationToken);

    private async Task Post<T>(string path, T body, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(path, body, JSON_OPTIONS, cancellationToken);

        if (response.IsSuccessStatusCode == false)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);

            throw new HttpRequestException($"A API respondeu {(int)response.StatusCode} em {path}: {error}", null, response.StatusCode);
        }
    }
}
