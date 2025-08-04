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
using Microsoft.Extensions.Localization;

namespace Application.Areas.Cart.Commands
{
    public  class CreateCart:IRequest
    {
    }

    public class CreateCartHandler
        (IAppDbContext appDb,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<Resources.Resources> localizer,
        ICurrentUserService currentUser)
        : IRequestHandler<CreateCart>
    {
        public async Task Handle(CreateCart request, CancellationToken cancellationToken)
        {
            var user=currentUser.GetCurrentUser();

            if (user == null)
                throw new ItemNotFoundException(localizer["NotFound"]);

            var cart = new Domain.Entities.Cart();

          await  appDb.carts.AddAsync(cart);

            await appDb.SaveChangesAsync();

            var userData=await userManager.FindByIdAsync(user);

            userData.CartID = cart.Id;

           await  userManager.UpdateAsync(userData);

            await appDb.SaveChangesAsync();



        }
    }
}
