namespace Dotnet10.WebApp.Common.DtoModels;

public class TodoitemDto
{
    public int WorkflowId { get; set; }
    public Guid WorkflowGuidId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
}
