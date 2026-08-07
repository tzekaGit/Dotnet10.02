using Dotnet10.Domain.Enums;

namespace Dotnet10.Domain.Entities;

public class Configuration : BaseGuidEntity
{
    public Guid? ParentId { get; set; }
    public Configuration? Parent { get; set; }
    public byte Level { get; set; } // 1..5
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Value { get; set; }
    public ConfigurationDataType ValueType { get; set; }
    public bool IsSelectable { get; set; }
    public bool IsTerminal { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public ICollection<Configuration> Children { get; set; } = new List<Configuration>();
}

