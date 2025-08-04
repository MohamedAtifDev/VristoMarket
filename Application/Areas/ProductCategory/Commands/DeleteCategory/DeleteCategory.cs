using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Product.Commands.DeleteProduct;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Application.Areas.ProductCategory.Commands.DeleteCategory
{
    public  record DeleteCategory(int ID):IRequest;
    public class DeleteCategoryHandler(
      IAppDbContext appDb,

      IStringLocalizer<Resources.Resources> localizer,
      ICacheService cache)
      : IRequestHandler<DeleteCategory>
    {
        public async Task Handle(DeleteCategory request, CancellationToken cancellationToken)
        {

            var category = appDb.productCategories
                                 .Where(a => a.Id == request.ID)
                                 .FirstOrDefault();



            if (category is null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var isRelatedToElement = await IsRelatedToElement(request.ID);

            if(isRelatedToElement)
                throw new Exception(localizer["IsRelatedToElement"]);

            appDb.productCategories.Remove(category);

            await appDb.SaveChangesAsync();

            await cache.DeleteAsync("*Category*");
        }

        private async Task<bool> IsRelatedToElement(int  iD)
        {
            return appDb.Products
                .Where(a => a.CategoryID == iD).Count() > 0;
        }
    }
    }
