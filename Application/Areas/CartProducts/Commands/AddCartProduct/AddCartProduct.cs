using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Cart.Commands;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace Application.Areas.CartProducts.Commands.AddCartProduct
{
    public  class AddCartProduct:IRequest
    {
        public int ProductID { get; set; }


        public int? Quantity { get; set; }

    }

    public class AddCartProductHandler
         (IAppDbContext appDb,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<Resources.Resources> localizer,
        ICurrentUserService currentUser)
        : IRequestHandler<AddCartProduct>
    {
        public  async Task Handle(AddCartProduct request, CancellationToken cancellationToken)
        {
            var user = currentUser.GetCurrentUser();

            if (user == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var userData = await userManager.FindByIdAsync(user);

            var cartID = userData.CartID;
            if (cartID is null)
            {
               cartID=await  CreateUserCart(userData);
            }


            var cartProduct = new Domain.Entities.CartProduct
            {
                CartID = cartID.Value,
                ProductID = request.ProductID,
                Quantity = request.Quantity??1
            };

          await  appDb.cartProducts.AddAsync(cartProduct);

            await appDb.SaveChangesAsync();
        }

        private async Task<int> CreateUserCart(ApplicationUser userData)
        {
            var cart = new Domain.Entities.Cart();

            await appDb.carts.AddAsync(cart);

            await appDb.SaveChangesAsync();



            userData.CartID = cart.Id;

            await userManager.UpdateAsync(userData);

            await appDb.SaveChangesAsync();

            return cart.Id;
        }
    }
    
}
