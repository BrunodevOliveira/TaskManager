namespace Base.Communication.Response;

public class ResponseProjectJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ResponseShortTaskJson> Tasks { get; set; } = [];
    public List<ResponseUserJson> Users { get; set; } = [];
}