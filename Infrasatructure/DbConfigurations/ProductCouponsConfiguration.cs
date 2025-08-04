using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DbConfigurations
{
    public  class ProductCouponsConfiguration
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductCoupons>(entity =>
            {
                entity.ToTable("ProductCoupon");

                entity.HasKey(a => new { a.ProductID, a.CouponID });
                entity.HasOne(a => a.Creator)
                  .WithMany(a => a.ProductCouponCreatBy)
                  .HasConstraintName("Fk_ProductCoupon_CreateBy")
                  .HasForeignKey(a => a.CreatedBy)
                  .OnDelete(deleteBehavior: DeleteBehavior.NoAction);


                entity.HasOne(a => a.Updater)
               .WithMany(a => a.ProductCouponUpdatedBy)
               .HasConstraintName("Fk_ProductCoupon_UpdatedBy")
               .HasForeignKey(a => a.UpdatedBy)
               .OnDelete(deleteBehavior: DeleteBehavior.NoAction);



                entity.HasOne(a => a.Deleter)
               .WithMany(a => a.ProductCouponDeletedBy)
               .HasConstraintName("Fk_ProductCoupon_DeletedBy")
               .HasForeignKey(a => a.DeletedBy)
               .OnDelete(deleteBehavior: DeleteBehavior.NoAction);



                 entity.HasOne(a => a.Product)
                 .WithMany(a => a.ProductCoupons)
                 .HasConstraintName("Fk_ProductCoupon_Product")
                 .HasForeignKey(a => a.ProductID)
                 .OnDelete(deleteBehavior: DeleteBehavior.NoAction);


                entity.HasOne(a => a.Coupon)
                        .WithMany(a => a.ProductCoupons)
                        .HasConstraintName("Fk_ProductCoupon_Coupon")
                        .HasForeignKey(a => a.CouponID)
                        .OnDelete(deleteBehavior: DeleteBehavior.NoAction);





            });
        }
    }
}
