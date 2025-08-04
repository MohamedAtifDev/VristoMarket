using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using API.Common;
using Application.Common.DTOs;
using Application.Common.Interfaces;
using Application.Common.Pagination;
using Mapster;
using MediatR;

namespace Application.Areas.Product.Queries.DropDownProducts
{
    public  class DropDownProducts: PaginationQuery<PaginatedList<GenericDropDown>>;

    public class DropDownProductsHandler
        (IAppDbContext appDb)
        : IRequestHandler<DropDownProducts, PaginatedList<GenericDropDown>>
    {
        public async Task<PaginatedList<GenericDropDown>> Handle(DropDownProducts request, CancellationToken cancellationToken)
        {
            return await appDb.Products
                 .Where(a => request.Search.Trim() == "" ||

                 (a.ArName.Contains(request.Search)
                 || a.EnName.Contains(request.Search)
                )).ProjectToType<GenericDropDown>()
                .PaginateAsync(request.Size, request.Page);

        }
    }


}
