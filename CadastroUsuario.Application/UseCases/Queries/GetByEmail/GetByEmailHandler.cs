using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetByEmail;

public class GetByEmailHandler : IRequestHandler<GetByEmailQuery, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetByEmailHandler(IUserRepository  userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }
    
    public async Task<UserResponse> Handle(GetByEmailQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        return _mapper.Map<UserResponse>(user);
    }
}