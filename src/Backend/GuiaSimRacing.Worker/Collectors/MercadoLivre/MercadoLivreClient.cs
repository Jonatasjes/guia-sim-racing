using GuiaSimRacing.Worker.Settings;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Headers;

namespace GuiaSimRacing.Worker.Collectors.MercadoLivre;

/// <summary>Resposta da API: o conteúdo, ou o status quando não deu certo.</summary>
public record MercadoLivreResponse<T>(HttpStatusCode Status, T? Data) where T : class;

/// <summary>Chamadas à API oficial do Mercado Livre, com o token do aplicativo.</summary>
public class MercadoLivreClient
{
    // O token vale 6 horas; renova antes para não vencer no meio de uma rodada.
    private static readonly TimeSpan TOKEN_LIFETIME = TimeSpan.FromHours(2);

    private readonly HttpClient _httpClient;
    private readonly MercadoLivreSettings _settings;
    private string? _token;
    private DateTime _tokenExpiresAt;

    public MercadoLivreClient(HttpClient httpClient, IOptions<MercadoLivreSettings> settings)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(_settings.ApiUrl);
    }

    /// <summary>Respostas 403 e 404 voltam para quem chamou, porque o sentido delas depende do recurso.</summary>
    /// <exception cref="CollectorUnavailableException">Credencial recusada, limite de consultas ou API fora do ar.</exception>
    public async Task<MercadoLivreResponse<T>> Get<T>(string path, CancellationToken cancellationToken) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetToken(cancellationToken));

        using var response = await Send(request, cancellationToken);

        if (response.IsSuccessStatusCode)
            return new MercadoLivreResponse<T>(response.StatusCode, await response.Content.ReadFromJsonAsync<T>(cancellationToken));

        if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound)
            return new MercadoLivreResponse<T>(response.StatusCode, null);

        // Token recusado antes da hora: a próxima rodada pede outro.
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            _token = null;

        throw new CollectorUnavailableException($"O Mercado Livre respondeu {(int)response.StatusCode} em {path}.");
    }

    private async Task<string> GetToken(CancellationToken cancellationToken)
    {
        if (_token is not null && DateTime.UtcNow < _tokenExpiresAt)
            return _token;

        if (string.IsNullOrWhiteSpace(_settings.ClientId) || string.IsNullOrWhiteSpace(_settings.ClientSecret))
            throw new CollectorUnavailableException("Faltam MercadoLivre:ClientId e MercadoLivre:ClientSecret nos user-secrets (veja o README).");

        using var request = new HttpRequestMessage(HttpMethod.Post, "/oauth/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret,
            })
        };

        using var response = await Send(request, cancellationToken);

        if (response.IsSuccessStatusCode == false)
            throw new CollectorUnavailableException($"O Mercado Livre recusou as credenciais do aplicativo ({(int)response.StatusCode}).");

        var token = await response.Content.ReadFromJsonAsync<MercadoLivreToken>(cancellationToken);

        _token = token?.AccessToken ?? throw new CollectorUnavailableException("O Mercado Livre não devolveu o token de acesso.");
        _tokenExpiresAt = DateTime.UtcNow + TOKEN_LIFETIME;

        return _token;
    }

    private async Task<HttpResponseMessage> Send(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && cancellationToken.IsCancellationRequested == false))
        {
            throw new CollectorUnavailableException("Não foi possível falar com a API do Mercado Livre.", exception);
        }
    }
}
