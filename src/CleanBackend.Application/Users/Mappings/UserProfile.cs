using AutoMapper;
using CleanBackend.Application.Users.Dtos;
using CleanBackend.Domain.Entities;

namespace CleanBackend.Application.Users.Mappings;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>();

        CreateMap<CreateUserRequest, User>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
        
        CreateMap<UpdateUserRequest, User>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Password, opt => opt.Ignore());
    }
}