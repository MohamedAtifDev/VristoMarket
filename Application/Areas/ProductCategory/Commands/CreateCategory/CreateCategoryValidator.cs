using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace Application.Areas.ProductCategory.Commands.CreateCategory
{
    public  class CreateCategoryValidator:AbstractValidator<CreateCategory>
    {
        private readonly IAppDbContext appDb;
        private readonly IStringLocalizer<Resources.Resources> localizer;

        public CreateCategoryValidator(IAppDbContext appDb,IStringLocalizer<Resources.Resources> localizer)
        {
            this.appDb = appDb;
            this.localizer = localizer;

            RuleFor(x => x)
                .MustAsync((command, props, CancellationToken) => IsNamesAlreadyExist(props.EnName, props.ArName))
                .WithMessage(localizer["AlreadyExists"]);

            RuleFor(x => x.ArName)
                .NotEmpty()
                .WithMessage(localizer["Required"])
                .MaximumLength(50)
                 .WithMessage(localizer["MaxLength", 50]);



            RuleFor(x => x.EnName)
               .NotEmpty()
               .WithMessage(localizer["Required"])
               .MaximumLength(50)
                .WithMessage(localizer["MaxLength", 50]);






            RuleFor(x => x.ArDescription)
                  .NotEmpty()
                  .WithMessage(localizer["Required"])
                  .MaximumLength(250)
                   .WithMessage(localizer["MaxLength", 250]);


            RuleFor(x => x.EnDescription)
                   .NotEmpty()
                   .WithMessage(localizer["Required"])
                   .MaximumLength(250)
                    .WithMessage(localizer["MaxLength", 250]);
        }

        private async Task<bool> IsNamesAlreadyExist(string enName, string arName)
        {
            return await appDb.productCategories
                .AnyAsync(a => a.EnName == enName || a.ArName == arName);
        }

    }
}
