namespace TaskManager.Communication.Response;
public class ResponseCreatedTaskJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
