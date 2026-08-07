using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Enums;

namespace DotNet10.Application.Common.Models.DtoModels;

/// <summary>
/// Configuration Dto
/// </summary>
public class ConfigurationDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Value { get; set; }
    public ConfigurationDataType DataType { get; set; }
    public bool IsSelectable { get; set; }
    public bool IsTerminal { get; set; }
    public int DisplayOrder { get; set; }

    public List<ConfigurationDto> Children { get; set; } = new();

    // --- Internal AutoMapper profile ---
    private class Mapping : Profile
    {
        public Mapping()
        {
            // Recursive mapping from entity to DTO
            CreateMap<Configuration, ConfigurationDto>()
                .ForMember(d => d.Children, opt => opt.MapFrom(src => src.Children));
        }
    }
}

