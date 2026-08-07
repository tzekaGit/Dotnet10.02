namespace Dotnet10.Domain.Entities;

public partial class TodoList : BaseIntEntity
{

    public string Title { get; set; } = null!;

    public string ColourCode { get; set; } = null!;

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset LastModified { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public virtual ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
}
