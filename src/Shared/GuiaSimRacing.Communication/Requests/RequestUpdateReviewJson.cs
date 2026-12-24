namespace GuiaSimRacing.Communication.Requests;

public class RequestUpdateReviewJson
{
    /// <summary>
    /// Texto do review em HTML (títulos, negrito, listas...), como sai do editor do admin.
    /// Vazio ou null remove o texto. O site limpa o HTML antes de exibir.
    /// </summary>
    public string? ReviewContent { get; set; }
}
