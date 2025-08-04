using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Entities
{
    public  class ProductCoupons: BaseAuditingEntity
    {
        public int CouponID {  get; set; }

        public int ProductID { get; set; }

        public Coupon Coupon { get; set; }

        public Product Product { get; set; }

       

    }
}
