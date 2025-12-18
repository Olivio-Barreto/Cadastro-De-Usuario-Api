using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserResponse>;