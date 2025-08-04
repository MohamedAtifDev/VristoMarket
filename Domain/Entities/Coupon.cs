using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Entities
{
    public  class Coupon: BaseAuditableEntity<int>
    {
        public string Text { get; set; } = null!;

        public decimal Percentage {  get; set; }

        public byte Type {  get; set; }

        public DateOnly StartDate { get; set; }


        public DateOnly EndDate { get; set; }

        public virtual ICollection<ProductCoupons> ProductCoupons { get; set; }


    }
}
