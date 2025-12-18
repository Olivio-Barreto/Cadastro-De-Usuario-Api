using CadastroUsuario.Application.DTOs;
using MediatR;

namespace CadastroUsuario.Application.UseCases.Queries.GetAll;

public record GetAllUsersQuery : IRequest<List<UserResponse>>;