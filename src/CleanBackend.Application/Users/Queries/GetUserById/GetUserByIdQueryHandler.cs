using AutoMapper;
using CleanBackend.Application.Interfaces;
using CleanBackend.Application.Users.Dtos;
using MediatR;

namespace CleanBackend.Application.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler(IUserRepository userRepository, IMapper mapper)
    : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id);
        var result = user is null ? null : mapper.Map<UserDto>(user);
        
        return result;
    }
}