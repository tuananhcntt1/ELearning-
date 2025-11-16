using AutoMapper;
using WebApp.DTOs;

namespace WebApp.MappingProfiles
{
    public class PagedResultConverter<TSource, TDestination>
        : ITypeConverter<PagedResult<TSource>, PagedResult<TDestination>>
    {
        public PagedResult<TDestination> Convert(
            PagedResult<TSource> source,
            PagedResult<TDestination> destination,
            ResolutionContext context
        )
        {
            return new PagedResult<TDestination>
            {
                Items = source.Items.Select(item => context.Mapper.Map<TDestination>(item)).ToList(),
                Metadata = source.Metadata, // shallow copy, same type
            };
        }
    }
}
