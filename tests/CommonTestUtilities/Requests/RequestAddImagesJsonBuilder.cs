using Bogus;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestAddImagesJsonBuilder
{
    public static RequestAddImagesJson Build(int count = 3)
    {
        return new Faker<RequestAddImagesJson>()
            .RuleFor(request => request.ImageUrls, f => Enumerable.Range(1, count)
                .Select(index => $"https://images.example.com/{f.Random.AlphaNumeric(8)}/{index}.webp")
                .ToList());
    }
}
