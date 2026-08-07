namespace Dotnet10.Domain.Entities;

public class AppConfigurationConfiguration : BaseGuidEntity
{
    public Guid AppConfigurationId { get; set; }
    public AppConfiguration AppConfiguration { get; set; } = null!;

    public Guid ConfigurationId { get; set; }
    public Configuration Configuration { get; set; } = null!;

    public DateTime CreatedOn { get; set; }
    public Guid CreatedBy { get; set; }
}
