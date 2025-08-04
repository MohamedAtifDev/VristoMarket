using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Product.Queries.GetProduct;
using Application.Areas.Product.Queries.PaginateProducts;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.ProductCategory.Queries.GetProductCategory
{
    public  record GetProductCategory(int ID):IRequest<ProductCategoryDTO>;

    public class GetProductCategoryHandler
     (IAppDbContext appDb,
     ICurrentUserService currentUser,
     IStringLocalizer<Resources.Resources> localizer)
     : IRequestHandler<GetProductCategory, ProductCategoryDTO>
    {
        public async Task<ProductCategoryDTO> Handle(GetProductCategory request, CancellationToken cancellationToken)
        {
            var Category = await appDb.productCategories
                .Include(a => a.Product)
                .FirstOrDefaultAsync(a => a.Id == request.ID);
                

            if (Category == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var result = Category.Adapt<ProductCategoryDTO>();

            return result;
        }
    }

}
