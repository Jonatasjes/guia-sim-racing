namespace GuiaSimRacing.Communication.Responses;

public class ResponseErrorJson
{
    public IList<string> Errors { get; private set; }

    public ResponseErrorJson(List<string> errorMessages) => Errors = errorMessages;

    public ResponseErrorJson(string errorMessage) => Errors = [errorMessage];
}
