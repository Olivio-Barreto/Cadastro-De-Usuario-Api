using AutoMapper;

namespace CadastroUsuario.Application.UseCases.Common.Mappings;

public abstract class BaseMapper<TEntity, TSource, TDestination> : Profile
{
    protected BaseMapper()
    {
        CreateMap<TSource, TEntity>();
        CreateMap<TEntity, TDestination>();
    }
}