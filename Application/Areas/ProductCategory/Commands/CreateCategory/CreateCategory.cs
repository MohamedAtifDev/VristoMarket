using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Mapster;
using MediatR;

namespace Application.Areas.ProductCategory.Commands.CreateCategory
{
    public  class CreateCategory:IRequest
    {
        public string ArName { get; set; } = null!;

        public string EnName { get; set; } = null!;

        public string ArDescription { get; set; } = null!;


        public string EnDescription { get; set; }= null!;
    }

    public class CreateCategoryHandler
        (IAppDbContext appDb)
        : IRequestHandler<CreateCategory>
    {
        public async  Task Handle(CreateCategory request, CancellationToken cancellationToken)
        {
            var data = request.Adapt<Domain.Entities.ProductCategory>();

           await  appDb.productCategories.AddAsync(data);

            await appDb.SaveChangesAsync();

        }
    }
}
