using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Images;

/// <summary>Regras de imagem compartilhadas por produtos e componentes.</summary>
internal static class ImageUrlsExtensions
{
    public const int MAX_IMAGES = 20;

    /// <summary>
    /// Valida o pedido e devolve uma lista nova com as imagens enviadas no fim, na ordem enviada.
    /// Links que já estão na lista são ignorados. Devolve null se não houver nada novo.
    /// </summary>
    public static List<string>? AppendImages(this List<string> current, RequestAddImagesJson request)
    {
        var result = new RequestAddImagesValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var newUrls = request.ImageUrls
            .Select(url => url.Trim())
            .Distinct()
            .Where(url => current.Contains(url) == false)
            .ToList();

        if (current.Count + newUrls.Count > MAX_IMAGES)
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.IMAGES_LIMIT, MAX_IMAGES)]);

        // Lista nova em vez de Add na existente, para o EF perceber a mudança na coluna.
        return newUrls.Count == 0 ? null : [.. current, .. newUrls];
    }

    public static ResponseImagesJson ToImagesResponse(this List<string> imageUrls) => new()
    {
        MainImageUrl = imageUrls.FirstOrDefault(),
        ImageUrls = [.. imageUrls]
    };
}
