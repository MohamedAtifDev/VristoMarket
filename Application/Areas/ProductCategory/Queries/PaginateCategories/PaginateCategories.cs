using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using API.Common;
using Application.Common.Interfaces;
using Application.Common.Pagination;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.ProductCategory.Queries.PaginateCategories
{
    public  class PaginateCategories:PaginationQuery<PaginatedList<ProductCategoryDTO>>
    {

    }

    public class PaginateCategoriesHandler
        (IAppDbContext appDb,
        IStringLocalizer<Resources.Resources> localizer)
        : IRequestHandler<PaginateCategories, PaginatedList<ProductCategoryDTO>>
    {
        public async  Task<PaginatedList<ProductCategoryDTO>> Handle(PaginateCategories request, CancellationToken cancellationToken)
        {
            return await appDb.productCategories
                .Include(a=>a.Product)
                .Where(a=>request.Search.Trim()=="" ||(a.ArName.Contains(request.Search)|| a.EnName.Contains(request.Search)))
                .ProjectToType<ProductCategoryDTO>()
                .sort(request.SortBy,request.SortOrder)
                .PaginateAsync(request.Size,request.Page);

        }
    }
}
