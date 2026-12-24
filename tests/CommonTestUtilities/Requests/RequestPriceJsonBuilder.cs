using Bogus;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestPriceJsonBuilder
{
    public static RequestPriceJson Build()
    {
        return new Faker<RequestPriceJson>()
            .RuleFor(request => request.CashPrice, f => f.Finance.Amount(100, 9000))
            .RuleFor(request => request.InstallmentPrice, f => f.Finance.Amount(9000, 10000))
            .RuleFor(request => request.InstallmentCount, _ => (short)10)
            .RuleFor(request => request.ShippingPrice, f => f.Finance.Amount(0, 200));
    }
}
