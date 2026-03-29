namespace TaskManager.Communication.Response;
public class ResponseErrorsJson
{
    public List<string> Errors { get; set; }

    public ResponseErrorsJson(){ }

    public ResponseErrorsJson(string error)
    {
        Errors = new List<string> { error };
    }

    public ResponseErrorsJson(List<string> errors)
    {
        Errors = errors;
    }
}
