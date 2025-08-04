using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.CartProducts.Commands.DeleteCartProduct
{
    public  record DeleteCartProduct(int ProductID):IRequest;

    public class DeleteCartProductHandler
        (IAppDbContext appDb,
       UserManager<ApplicationUser> userManager,
       IStringLocalizer<Resources.Resources> localizer,
       ICurrentUserService currentUser)
       : IRequestHandler<DeleteCartProduct>
    {
        public async Task Handle(DeleteCartProduct request, CancellationToken cancellationToken)
        {
            var user = currentUser.GetCurrentUser();

            if (user == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var userData = await userManager.FindByIdAsync(user);

            var data = await appDb.cartProducts
                .Where(a => a.ProductID == request.ProductID && a.CartID == userData.CartID)
                .FirstOrDefaultAsync();

            if(data is null)
                throw new ItemNotFoundException(localizer["NotFound"]);



             appDb.cartProducts.Remove(data);

            await appDb.SaveChangesAsync();
        }

    }

}
