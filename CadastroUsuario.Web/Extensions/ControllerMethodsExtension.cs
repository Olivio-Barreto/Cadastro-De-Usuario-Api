using CadastroUsuario.Application.UseCases.Commands.Authentication;
using CadastroUsuario.Application.UseCases.Commands.Create;
using CadastroUsuario.Application.UseCases.Commands.Delete;
using CadastroUsuario.Application.UseCases.Commands.Update;
using CadastroUsuario.Application.UseCases.Queries.GetAll;
using CadastroUsuario.Application.UseCases.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CadastroUsuario.Web.Extensions;

public static class ControllerMethodsExtension
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("v1");

        group.MapGet("/hello", () => "Hello World!");

        group.MapPost("/auth/login", async (IMediator mediator, [FromBody] LoginCommand command) =>
        {
            var answer = await mediator.Send(command);
            return Results.Ok(answer);
        });

        // READ
        group.MapGet("/users", async (IMediator mediator, [FromBody] GetAllUsersQuery query) =>
        {
            var answer = await mediator.Send(query);
            return Results.Ok(answer);
        }).RequireAuthorization();
        
        group.MapGet("/user", async (IMediator mediator, [FromBody] GetUserByIdQuery query) =>
        {
            var answer = await mediator.Send(query);
            return Results.Ok(answer);
        }).RequireAuthorization();

        //CREATE
        group.MapPost("/create", async (IMediator mediator, [FromBody] CreateUserCommand command) =>
        {
            var answer = await mediator.Send(command);
            return Results.Created("/user", answer);
        });

        // UPDATE
        group.MapPut("/update", async (IMediator mediator, [FromBody] UpdateUserCommand command) =>
        {
            var answer = await mediator.Send(command);
            return Results.Ok(answer);
        }).RequireAuthorization();

        // DELETE
        group.MapDelete("/delete", async (IMediator mediator, [FromBody] DeleteUserCommand command) =>
        {
            var answer = await mediator.Send(command);
            return Results.Ok(answer);
        }).RequireAuthorization("AdminPolicy");
    }
}