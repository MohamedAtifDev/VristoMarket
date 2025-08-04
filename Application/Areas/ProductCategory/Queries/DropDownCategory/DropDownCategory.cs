using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using API.Common;
using Application.Areas.Product.Queries.DropDownProducts;
using Application.Common.DTOs;
using Application.Common.Interfaces;
using Application.Common.Pagination;
using Mapster;
using MediatR;

namespace Application.Areas.ProductCategory.Queries.DropDownCategory
{
    public  class DropDownCategory:PaginationQuery<PaginatedList<GenericDropDown>>
    {
    }
    public class DropDownCategoryHandler
        (IAppDbContext appDb)
        : IRequestHandler<DropDownCategory, PaginatedList<GenericDropDown>>
    {
        public async Task<PaginatedList<GenericDropDown>> Handle(DropDownCategory request, CancellationToken cancellationToken)
        {
            return await appDb.productCategories
                 .Where(a => request.Search.Trim() == "" ||

                 (a.ArName.Contains(request.Search)
                 || a.EnName.Contains(request.Search)
                )).ProjectToType<GenericDropDown>()
               
                .PaginateAsync(request.Size, request.Page);

        }
    }

}
