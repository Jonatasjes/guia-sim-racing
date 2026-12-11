using System.Net;

namespace GuiaSimRacing.Exceptions.ExceptionsBase;

public abstract class GuiaSimRacingException : System.Exception
{
    public abstract HttpStatusCode GetStatusCode();
    public abstract List<string> GetErrorMessages();
}
