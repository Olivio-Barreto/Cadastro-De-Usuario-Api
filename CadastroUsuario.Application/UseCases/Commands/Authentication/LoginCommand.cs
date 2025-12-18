using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Authentication;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;