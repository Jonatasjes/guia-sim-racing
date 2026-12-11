using Bogus;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestCategoryJsonBuilder
{
    public static RequestCategoryJson Build()
    {
        return new Faker<RequestCategoryJson>()
            .RuleFor(request => request.Name, f => f.Commerce.Department());
    }
}
