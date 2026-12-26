using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>
/// Dados de um componente (a peça). Só o bloco de detalhes do tipo do componente vem preenchido
/// (ex.: uma pedaleira traz <see cref="Pedal"/> e os outros blocos vêm nulos).
/// </summary>
public class ResponseComponentJson
{
    public Guid Id { get; set; }

    /// <summary>
    /// Id do produto avulso desse componente, quando ele também é vendido sozinho (ex.: a base de um kit).
    /// Null se o componente só vem em kits.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>Endereço no site do produto avulso. Null quando productId é null.</summary>
    public string? ProductSlug { get; set; }

    public string Sku { get; set; } = string.Empty;
    public ComponentType ComponentType { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; }
    public decimal? WeightKg { get; set; }
    public List<ConnectionType> Connections { get; set; } = [];
    public string? Notes { get; set; }

    /// <summary>Imagem principal da peça. Null se ela não tem imagem.</summary>
    public string? MainImageUrl { get; set; }

    /// <summary>Imagens da peça, na ordem de exibição.</summary>
    public List<string> ImageUrls { get; set; } = [];

    public ResponseWheelBaseDetailsJson? WheelBase { get; set; }
    public ResponseSteeringWheelDetailsJson? SteeringWheel { get; set; }
    public ResponsePedalDetailsJson? Pedal { get; set; }
    public ResponseShifterDetailsJson? Shifter { get; set; }
    public ResponseHandbrakeDetailsJson? Handbrake { get; set; }
    public ResponseAccessoryDetailsJson? Accessory { get; set; }
    public ResponseCockpitDetailsJson? Cockpit { get; set; }
    public ResponseSeatDetailsJson? Seat { get; set; }
    public ResponseMonitorStandDetailsJson? MonitorStand { get; set; }

    /// <summary>Compatibilidades em que esse componente aparece, como origem ou como destino.</summary>
    public List<ResponseCompatibilityJson> Compatibilities { get; set; } = [];
}
