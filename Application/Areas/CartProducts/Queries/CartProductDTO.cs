using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Areas.CartProducts.Queries
{
    public  class CartProductDTO
    {
        public int ProductID {  get; set; }

        public string ProductArName { get; set; } = null!;


        public string ProductEnName { get; set; } = null!;


        public string ProductArDescription { get; set; } = null!;


        public string ProductEnDescription { get; set; } = null!;

        public int CartID {  get; set; }

        public string ImagePath { get; set; } = null!;

        public int Quantity {  get; set; }

        public string UserName {  get; set; } = null!;
    }
}
