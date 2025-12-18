using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Entities;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Create
{
    public sealed class CreateUserHandler : IRequestHandler<CreateUserCommand, UserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserHandler(IUserRepository userRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            bool exists = await _userRepository.ExistsByEmailAsync(request.Email);

            if (exists)
                throw new InvalidOperationException("This user already exists.");

            
            var user = _mapper.Map<User>(request);
            _userRepository.Create(user);

            await _unitOfWork.CommitAsync(cancellationToken);

            var answer = _mapper.Map<UserResponse>(user);

            return answer;
        }
    }
}