using Bogus;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestProductJsonBuilder
{
    public static RequestProductJson Build()
    {
        return new Faker<RequestProductJson>()
            .RuleFor(request => request.Name, f => f.Commerce.ProductName())
            .RuleFor(request => request.Brand, f => f.Company.CompanyName())
            .RuleFor(request => request.Model, f => f.Random.AlphaNumeric(8))
            .RuleFor(request => request.Tier, f => f.PickRandom<ProductTier>())
            .RuleFor(request => request.ReviewContent, f => f.Lorem.Paragraph())
            .RuleFor(request => request.YoutubeUrl, f => $"https://www.youtube.com/watch?v={f.Random.AlphaNumeric(11)}")
            .RuleFor(request => request.ImageUrl, f => f.Image.PicsumUrl())
            .RuleFor(request => request.CategoryIds, f => [Guid.NewGuid(), Guid.NewGuid()]);
    }
}
