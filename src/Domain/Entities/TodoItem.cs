namespace Dotnet10.Domain.Entities;

public partial class TodoItem : BaseIntEntity
{

    public int ListId { get; set; }

    public string Title { get; set; } = null!;

    public string? Note { get; set; }

    public int Priority { get; set; }

    public DateTime? Reminder { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset LastModified { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public virtual TodoList List { get; set; } = null!;

    private bool _done;
    public bool Done
    {
        get => _done;
        set
        {
            if (value && !_done)
            {
                AddDomainEvent(new TodoItemCompletedEvent(this));
            }

            _done = value;
        }
    }
}
