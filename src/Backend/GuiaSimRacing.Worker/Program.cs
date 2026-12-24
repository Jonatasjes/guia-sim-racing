using GuiaSimRacing.Worker;
using GuiaSimRacing.Worker.Api;
using GuiaSimRacing.Worker.Collectors;
using GuiaSimRacing.Worker.Collectors.MercadoLivre;
using GuiaSimRacing.Worker.Settings;

// Uso:
//   dotnet run                    fica rodando e coleta de tempos em tempos
//   dotnet run -- once            coleta tudo uma vez e termina
//   dotnet run -- check <link>    mostra o que seria coletado de um link, sem gravar nada
var command = args.FirstOrDefault()?.ToLowerInvariant();

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { ContentRootPath = AppContext.BaseDirectory });

builder.Services.Configure<CollectionSettings>(builder.Configuration.GetSection("Collection"));
builder.Services.Configure<MercadoLivreSettings>(builder.Configuration.GetSection("MercadoLivre"));

builder.Services.AddHttpClient(nameof(GuiaApiClient));
builder.Services.AddHttpClient(nameof(MercadoLivreClient), client => client.Timeout = TimeSpan.FromSeconds(30));

// Uma instância só de cada: o token e os nomes dos vendedores são reaproveitados entre as chamadas.
builder.Services.AddSingleton(provider => ActivatorUtilities.CreateInstance<GuiaApiClient>(provider, CreateHttpClient(provider, nameof(GuiaApiClient))));
builder.Services.AddSingleton(provider => ActivatorUtilities.CreateInstance<MercadoLivreClient>(provider, CreateHttpClient(provider, nameof(MercadoLivreClient))));

builder.Services.AddSingleton<IPriceCollector, MercadoLivreCollector>();
builder.Services.AddSingleton<PriceCollection>();

if (command is null)
    builder.Services.AddHostedService<CollectionWorker>();

using var host = builder.Build();

switch (command)
{
    case null:
        await host.RunAsync();
        return 0;

    case "once":
        await host.Services.GetRequiredService<PriceCollection>().Run(onlyDue: false, CancellationToken.None);
        return 0;

    case "check" when args.Length == 2 && Uri.TryCreate(args[1], UriKind.Absolute, out var url):
        return await Check(url);

    default:
        Console.Error.WriteLine("Uso: dotnet run [-- once | -- check <link do anúncio>]");
        return 1;
}

async Task<int> Check(Uri url)
{
    var collector = host.Services.GetServices<IPriceCollector>().FirstOrDefault(collector => collector.CanCollect(url));

    if (collector is null)
    {
        Console.WriteLine("Ainda não há coleta automática para essa loja.");
        return 1;
    }

    try
    {
        var result = await collector.Collect(url, CancellationToken.None);

        Console.WriteLine(result switch
        {
            CollectionResult.Collected price => $"Preço: R$ {price.CashPrice} | Frete: {(price.ShippingPrice is 0 ? "grátis" : "não informado")} | Vendido por: {price.SoldBy}",
            CollectionResult.Failed failure => $"Erro: {failure.Message}",
            CollectionResult.Skipped skipped => $"Ignorado: {skipped.Reason}",
            _ => string.Empty
        });

        return result is CollectionResult.Collected ? 0 : 1;
    }
    catch (CollectorUnavailableException exception)
    {
        Console.WriteLine($"Sem acesso: {exception.Message}");
        return 1;
    }
}

static HttpClient CreateHttpClient(IServiceProvider provider, string name) =>
    provider.GetRequiredService<IHttpClientFactory>().CreateClient(name);
