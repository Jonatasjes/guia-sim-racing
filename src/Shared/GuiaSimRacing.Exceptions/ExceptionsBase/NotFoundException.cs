using System.Net;

namespace GuiaSimRacing.Exceptions.ExceptionsBase;

public class NotFoundException : GuiaSimRacingException
{
    private readonly string _message;

    public NotFoundException(string message)
    {
        _message = message;
    }

    public override List<string> GetErrorMessages() => [_message];

    public override HttpStatusCode GetStatusCode() => HttpStatusCode.NotFound;
}
