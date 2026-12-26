using Bogus;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestComparisonJsonBuilder
{
    public static RequestComparisonJson Build(int productCount = 2)
    {
        return new Faker<RequestComparisonJson>()
            .RuleFor(request => request.Title, f => f.Commerce.ProductName())
            .RuleFor(request => request.Slug, _ => "r5-vs-r9")
            .RuleFor(request => request.Summary, f => f.Lorem.Sentence())
            .RuleFor(request => request.Content, f => $"<p>{f.Lorem.Paragraph()}</p>")
            .RuleFor(request => request.YoutubeUrl, _ => "https://youtu.be/dQw4w9WgXcQ")
            .RuleFor(request => request.Status, _ => ComparisonStatus.Published)
            .RuleFor(request => request.ProductIds, _ => Enumerable.Range(1, productCount).Select(_ => Guid.NewGuid()).ToList());
    }
}
