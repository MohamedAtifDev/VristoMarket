using API.Attributes;
using API.Extentions;
using Application.Areas.Product.Commands.CreateProduct;
using Application.Areas.Product.Commands.DeleteProduct;
using Application.Areas.Product.Commands.UpdateProduct;
using Application.Areas.Product.Queries.DropDownProducts;
using Application.Areas.Product.Queries.GetProduct;
using Application.Areas.Product.Queries.PaginateProducts;
using Application.Areas.ProductCategory.Commands.CreateCategory;
using Application.Areas.ProductCategory.Commands.DeleteCategory;
using Application.Areas.ProductCategory.Commands.UpdateCategory;
using Application.Areas.ProductCategory.Queries.DropDownCategory;
using Application.Areas.ProductCategory.Queries.GetProductCategory;
using Application.Areas.ProductCategory.Queries.PaginateCategories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Areas.ProductCategory
{
    [Route("api/[controller]")]
    [ApiController]
    [HasPermission]
    public class CategoryController(ISender sender) : ControllerBase
    {
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateCategory command)
            {
                return await sender.Send(command).ToGenericResponse();
            }

            [HttpPut]
            public async Task<IActionResult> Update([FromBody] UpdateCategory command)
            {
                return await sender.Send(command).ToGenericResponse();
            }

            [HttpDelete("{ID}")]
            public async Task<IActionResult> Delete([FromRoute] DeleteCategory command)
            {
                return await sender.Send(command).ToGenericResponse();
            }


            [HttpGet]
            [Cache(600)]
            public async Task<IActionResult> Paginate([FromQuery] PaginateCategories command)
            {
                return await sender.Send(command).ToGenericResponse();
            }

            [HttpGet("{ID}")]

            public async Task<IActionResult> GetByID([FromRoute] GetProductCategory command)
            {
                return await sender.Send(command).ToGenericResponse();
            }


            [HttpGet("DropDown")]
            public async Task<IActionResult> DropDown([FromQuery] DropDownCategory command)
            {
                return await sender.Send(command).ToGenericResponse();
            }
        }
    }
    
