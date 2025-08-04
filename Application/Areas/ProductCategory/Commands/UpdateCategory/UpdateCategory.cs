using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Application.Areas.ProductCategory.Commands.UpdateCategory
{
    public  class UpdateCategory:IRequest
    {
        public int Id { get; set; }
        public string ArName { get; set; } = null!;

        public string EnName { get; set; } = null!;

        public string ArDescription { get; set; } = null!;


        public string EnDescription { get; set; } = null!;
    }

    public class UpdateCategoryHandler
    (IAppDbContext appDb,
        IStringLocalizer<Resources.Resources> localizer,
        ICacheService cache)
    : IRequestHandler<UpdateCategory>
    {
        public async Task Handle(UpdateCategory request, CancellationToken cancellationToken)
        {
            var Product=appDb.productCategories
                .FirstOrDefault(m=>m.Id==request.Id);

            if (Product == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var data = request.Adapt<Domain.Entities.ProductCategory>();

             appDb.productCategories.Update(data);

            await appDb.SaveChangesAsync();


            await cache.DeleteAsync("*Category*");
        }
    }
}
