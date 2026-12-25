using System.Net;

namespace GuiaSimRacing.Exceptions.ExceptionsBase;

public class InvalidLoginException : GuiaSimRacingException
{
    public override List<string> GetErrorMessages() => [ResourceMessagesException.LOGIN_INVALID];

    public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
}
