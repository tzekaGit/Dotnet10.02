using Dotnet10.Domain.Enums;

namespace Dotnet10.Domain.Entities;

public class AppConfiguration : BaseGuidEntity
{
    public string VersionCode { get; set; } = null!;
    public string VersionName { get; set; } = null!;

    public ConfigurationStatus Status { get; set; }

    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    public ICollection<AppConfigurationConfiguration> Roots { get; set; }
            = new List<AppConfigurationConfiguration>();
}
