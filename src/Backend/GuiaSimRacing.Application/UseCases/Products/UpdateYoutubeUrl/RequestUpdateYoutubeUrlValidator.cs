using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;

public class RequestUpdateYoutubeUrlValidator : AbstractValidator<RequestUpdateYoutubeUrlJson>
{
    public const int URL_MAX_LENGTH = 500;

    private static readonly string[] YoutubeHosts = ["youtube.com", "www.youtube.com", "m.youtube.com", "music.youtube.com", "youtu.be", "www.youtube-nocookie.com", "youtube-nocookie.com"];

    public RequestUpdateYoutubeUrlValidator()
    {
        // Vazio remove o vídeo; só valida quando veio um link.
        When(request => string.IsNullOrWhiteSpace(request.YoutubeUrl) == false, () =>
        {
            RuleFor(request => request.YoutubeUrl)
                .Must(url => url!.Trim().Length <= URL_MAX_LENGTH).WithMessage(ResourceMessagesException.YOUTUBE_URL_MAX_LENGTH)
                .Must(url => IsYoutubeUrl(url!.Trim())).WithMessage(ResourceMessagesException.YOUTUBE_URL_INVALID);
        });
    }

    /// <summary>Link absoluto http/https de um domínio do YouTube.</summary>
    public static bool IsYoutubeUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && YoutubeHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase);
    }
}
