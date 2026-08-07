using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Enums;

namespace DotNet10.Application.Common.Models.DtoModels;

/// <summary>
/// Configuration Dto
/// </summary>
public class AppConfigurationDto
{
    public Guid Id { get; set; }
    public string VersionCode { get; set; } = null!;
    public string VersionName { get; set; } = null!;
    public ConfigurationStatus Status { get; set; }
    public ConfigurationDataType DataType { get; set; }
    public bool IsSelectable { get; set; }
    public bool IsTerminal { get; set; }
    public int DisplayOrder { get; set; }
    private class Mapping : Profile
    {
        public Mapping()
        {
            // Recursive mapping from entity to DTO
            CreateMap<AppConfiguration, AppConfigurationDto>().ForMember(d => d.VersionCode,
                      opt => opt.MapFrom(src => src.VersionCode));
        }
    }
}

