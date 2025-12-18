using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Commands.Delete;

public record DeleteUserCommand(Guid Id) : IRequest<UserResponse>;