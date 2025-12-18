using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Delete;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private  readonly IMapper _mapper;

    public DeleteUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    public async Task<UserResponse> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        _userRepository.Delete(user);
        await _unitOfWork.CommitAsync(cancellationToken);
        return _mapper.Map<UserResponse>(user);
    }
}