using Dotnet10.Domain.Entities;
using Dotnet10.Domain.Enums;

namespace DotNet10.Application.Common.Models.BriefDto;

/// <summary>
/// Configuration Brief Dto
/// </summary>
public class ConfigurationBriefDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Value { get; set; }
    public ConfigurationDataType DataType { get; set; }
    public int DisplayOrder { get; set; }

    public List<ConfigurationBriefDto> ChildrenBrief { get; set; } = new();

    // --- Internal AutoMapper profile ---
    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Configuration, ConfigurationBriefDto>()
                .ForMember(d => d.ChildrenBrief,
                    opt => opt.MapFrom(
                        src => src.Children
                            .Select(c => new ConfigurationBriefDto
                            {
                                Id = c.Id,
                                Code = c.Code,
                                Name = c.Name,
                                Value = c.Value,
                                DisplayOrder = c.DisplayOrder
                            })));
        }
    }
}

