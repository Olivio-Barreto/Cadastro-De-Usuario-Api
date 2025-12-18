using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetByName;

public class GetByNameHandler : IRequestHandler<GetByNameQuery, List<UserResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetByNameHandler(IUserRepository  userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }
    
    public async Task<List<UserResponse>> Handle(GetByNameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByNameAsync(request.Name);
        return _mapper.Map<List<UserResponse>>(user);
    }
}