namespace GuiaSimRacing.Worker.Settings;

public class CollectionSettings
{
    /// <summary>Endereço da API do Guia Sim Racing.</summary>
    public string ApiUrl { get; set; } = string.Empty;

    /// <summary>Chave que a API confere, igual à Collection:ApiKey dela. Fica nos user-secrets.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Tempo mínimo entre duas coletas do mesmo anúncio.</summary>
    public double IntervalHours { get; set; } = 12;

    /// <summary>Pausa entre um anúncio e outro, para não sobrecarregar a loja.</summary>
    public double DelayBetweenListingsSeconds { get; set; } = 2;
}
