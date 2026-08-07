using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Common.Models.BriefDto;

public class UserBriefDto
{
    public int Id { get; init; }

    public string UserName { get; init; } = string.Empty;

    public bool Done { get; init; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<User, UserBriefDto>();
        }
    }
}
