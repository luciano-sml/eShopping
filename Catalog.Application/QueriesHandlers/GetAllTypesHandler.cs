using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Domain.Repositories;
using MediatR;

namespace Catalog.Application.Handlers;

public class GetAllTypesHandler : IRequestHandler<GetAllTypesQuery, IList<CategoryResponse>>
{
    private readonly ICategoryRepository _typesRepository;

    public GetAllTypesHandler(ICategoryRepository typesRepository)
    {
        _typesRepository = typesRepository;
    }
    public async Task<IList<CategoryResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
    {
        var typesList = await _typesRepository.GetAllCategories();
        var typesResponseList = CategoryMapper.Mapper.Map<IList<CategoryResponse>>(typesList);
        return typesResponseList;
    }
}