using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Product.Queries.PaginateProducts;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.Product.Queries.GetProduct
{
    public  record GetProduct(int ID):IRequest<ProductDTO>;

    public class GetProductHandler
        (IAppDbContext appDb,
        ICurrentUserService currentUser,
        IStringLocalizer<Resources.Resources> localizer)
        : IRequestHandler<GetProduct, ProductDTO>
    {
        public async Task<ProductDTO> Handle(GetProduct request, CancellationToken cancellationToken)
        {
            var Product =await appDb.Products
                .Include(a=>a.OrderProducts)
                .Include(a=>a.Category)
                .Where(a=>a.Id==request.ID)
                .FirstOrDefaultAsync();

            if (Product == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var result = Product.Adapt<ProductDTO>();

            return result;
        }
    }


}
