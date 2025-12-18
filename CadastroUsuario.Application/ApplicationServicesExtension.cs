using CadastroUsuario.Application.Shared;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CadastroUsuario.Application;

public static class ApplicationServicesExtension
{
    public static void MapApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ApplicationServicesExtension).Assembly);
        services.AddValidatorsFromAssembly(typeof(ApplicationServicesExtension).Assembly);
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(ApplicationServicesExtension).Assembly);
        });
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    }
}