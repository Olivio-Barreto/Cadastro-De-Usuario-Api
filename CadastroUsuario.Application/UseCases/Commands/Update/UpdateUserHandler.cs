using AutoMapper;
using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Entities;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Update;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    public async Task<UserResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);

        if (request.Email is not null)
        {
           if (await _userRepository.ExistsByEmailAsync(request.Email)) 
               throw new InvalidOperationException("Email já existente.");
        }

        SetUserFromRequest(user, request);
        _userRepository.Update(user);
        
        await _unitOfWork.CommitAsync(cancellationToken);
        return _mapper.Map<UserResponse>(user);
    }
    
    private static void SetUserFromRequest(User user, UpdateUserCommand request)
    {
        user.SetName(request.Name ?? user.Name); 
        user.SetEmail(request.Email ?? user.Email); 
        user.SetPassword(request.Password ?? user.Password);
        user.SetRole(request.Role ?? user.Role);
    }
}