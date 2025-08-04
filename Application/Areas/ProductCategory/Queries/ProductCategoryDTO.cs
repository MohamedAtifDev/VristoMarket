using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Areas.ProductCategory.Queries
{
    public  class ProductCategoryDTO
    {
        public int Id { get; set; }
        public string ArName { get; set; }

        public string EnName { get; set; }

        public string ArDescription { get; set; }


        public string EnDescription { get; set; }

        public int TotalOfProducts {  get; set; }
    }
}
