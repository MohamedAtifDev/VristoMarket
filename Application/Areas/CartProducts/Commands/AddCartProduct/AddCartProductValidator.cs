using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.CartProducts.Commands.AddCartProduct
{
    public  class AddCartProductValidator:AbstractValidator<AddCartProduct>
    {
        private readonly IAppDbContext appDb;
        private readonly IStringLocalizer<Resources.Resources> localizer;

        public AddCartProductValidator(IAppDbContext appDb, IStringLocalizer<Resources.Resources> localizer)
        {
            this.appDb = appDb;
            this.localizer = localizer;

            RuleFor(a => a.ProductID)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MustAsync((command, ProductID,CancellationToken)=>IsValidProduct(ProductID));


            RuleFor(a => a.Quantity)
                .GreaterThanOrEqualTo(1)
                .WithMessage(localizer["MinValueIs", 1]);

                
               




        }

        private async Task<bool> IsValidProduct(int productID)
        {
            return await appDb.Products
                 .AnyAsync(a => a.Id == productID);
        }
    }
}
