using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using API.Common;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Pagination;
using Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.CartProducts.Queries.GetCartPeroducts
{
    public class GetCartProducts:PaginationQuery<PaginatedList<CartProductDTO>>
    {
    }

    public class GetCartProductsHandler(
        IAppDbContext appDb,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<Resources.Resources> localizer,
        ICurrentUserService currentUser
        )
        : IRequestHandler<GetCartProducts, PaginatedList<CartProductDTO>>
    {
        public async Task<PaginatedList<CartProductDTO>> Handle(GetCartProducts request, CancellationToken cancellationToken)
        {
            var user = currentUser.GetCurrentUser();

            if (user == null)
                throw new ItemNotFoundException(localizer["NotFound"]);


            var userData = await userManager.FindByIdAsync(user);

            return await appDb.cartProducts
                    .Include(a => a.Product)
                    .Include(A => A.Cart)
                      .ThenInclude(A => A.ApplicationUser)
                .Where(A => A.CartID == userData.CartID)
                .Where(a => request.Search.Trim() == "" || a.Product.ArName.Contains(request.Search) || a.Product.EnName.Contains(request.Search))
                .ProjectToType<CartProductDTO>()
                .PaginateAsync(request.Size, request.Page);


                

        }
    }
}
