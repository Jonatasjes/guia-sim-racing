using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

/// <summary>
/// Atualização parcial de produto. Campo ausente ou null mantém o valor atual.
/// Em Brand, Model, ReviewContent e YoutubeUrl, string vazia limpa o valor.
/// Em CategoryIds, lista vazia remove todas as categorias.
/// </summary>
public class RequestPatchProductJson
{
    public string? Name { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public ProductTier? Tier { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }
    public List<Guid>? CategoryIds { get; set; }
}
