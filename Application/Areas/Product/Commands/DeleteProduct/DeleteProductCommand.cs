using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Product.Commands.UpdateProduct;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.Product.Commands.DeleteProduct
{
    public  record DeleteProductCommand(int ID):IRequest;
    public class DeleteProductCommandHandler(
      IAppDbContext appDb,
      IStorageService storage,
      IStringLocalizer<Resources.Resources> localizer,
      ICacheService cache)
      : IRequestHandler<DeleteProductCommand>
    {
        public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {

            var Product = appDb.Products
                                 .Where(a => a.Id == request.ID)
                                 .FirstOrDefault();



            if (Product is null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var isRelatedToElement = await IsRelatedToElement(request.ID);

            if (isRelatedToElement)
                throw new Exception(localizer["IsRelatedToElement"]);



            storage.RemoveFile(Product.ImageName);
          
            appDb.Products.Remove(Product);
            
            await appDb.SaveChangesAsync();

            await cache.DeleteAsync("*Product*");
        }

        private async Task<bool> IsRelatedToElement(int iD)
        {
            var sqlQuery = @$"SELECT CASE
WHEN EXISTS (
    SELECT 1 FROM OrderProduct WHERE ProductId = {iD}
    UNION ALL
    SELECT 1 FROM WishList WHERE ProductId = {iD}
    UNION ALL
    SELECT 1 FROM CartProduct WHERE ProductId ={iD}
)
THEN 1
ELSE 0
END AS IsRelatedToElement";

           var command= appDb.Database.GetDbConnection().CreateCommand();
            command.CommandText = sqlQuery;
            command.CommandType=System.Data.CommandType.Text;

            await appDb.Database.OpenConnectionAsync();
            var result = await command.ExecuteScalarAsync();
            int isRelated = (result == DBNull.Value) ? 0 : Convert.ToInt32(result);

            return isRelated == 1;



        }
    }
}
