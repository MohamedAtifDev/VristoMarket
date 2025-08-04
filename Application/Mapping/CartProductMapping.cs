using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Areas.CartProducts.Queries;
using Application.Areas.ProductCategory.Queries;
using Domain.Entities;
using Mapster;

namespace Application.Mapping
{
    public  class CartProductMapping
    {
        public static void Run()
        {
            TypeAdapterConfig<CartProduct, CartProductDTO>.NewConfig()
              .Map(src => src.Quantity, dest => dest.Quantity)
              .Map(src => src.CartID, dest => dest.CartID)
              .Map(src => src.ProductArName, dest => dest.Product.ArName)
              .Map(src => src.ProductArDescription, dest => dest.Product.ArDescription)
              .Map(src => src.ProductEnDescription, dest => dest.Product.EnDescription)
              .Map(src => src.ProductEnName, dest => dest.Product.EnName)
              .Map(src => src.ProductID, dest => dest.ProductID)
              .Map(src => src.ImagePath, dest => dest.Product.ImageName)
              .Map(src => src.UserName, dest => dest.Cart.ApplicationUser.UserName)

              ;
        }
    }
}
