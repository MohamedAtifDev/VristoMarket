using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.Product.Queries.PaginateProducts;
using Application.Areas.ProductCategory.Queries;
using Domain.Entities;
using Mapster;

namespace Application.Mapping
{
    public  class ProductCategoryMapping
    {
        public static void Run()
        {
            TypeAdapterConfig<ProductCategory, ProductCategoryDTO>.NewConfig()
               .Map(src => src.TotalOfProducts, dest => dest.Product.Count());
              
        }
    }
}
