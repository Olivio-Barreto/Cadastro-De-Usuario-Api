using CadastroUsuario.Application.DTOs;
using CadastroUsuario.Domain.Interfaces;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Authentication;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginHandler(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }
    
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (request.Password != user.Password)
        {
            const string errorMessage = "Invalid Credentials";
            throw new UnauthorizedAccessException(errorMessage);
        }
        
        string token = _tokenService.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            Succeeded = true
        };
    }
}