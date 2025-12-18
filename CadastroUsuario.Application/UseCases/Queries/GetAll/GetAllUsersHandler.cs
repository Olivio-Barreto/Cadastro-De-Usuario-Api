using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetAll
{
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<UserResponse>> 
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetAllUsersHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
    
        public async Task<List<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var  users = await _userRepository.GetAllAsync();
            return _mapper.Map<List<UserResponse>>(users);
        }
    }
}