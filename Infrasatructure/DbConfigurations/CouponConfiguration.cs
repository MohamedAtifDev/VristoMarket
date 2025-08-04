using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DbConfigurations
{
    public  class CouponConfiguration
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.ToTable("Coupon");

                entity.Property(a => a.Percentage).HasColumnType("Decimal(5,2)");
                entity.Property(A => A.Text).HasMaxLength(10);
                entity.HasOne(a => a.Creator)
                  .WithMany(a => a.CouponCreatedBy)
                  .HasConstraintName("Fk_Coupon_CreateBy")
                  .HasForeignKey(a => a.CreatedBy)
                  .OnDelete(deleteBehavior: DeleteBehavior.NoAction);


                entity.HasOne(a => a.Updater)
               .WithMany(a => a.CouponUpdatedBy)
               .HasConstraintName("Fk_Coupon_UpdatedBy")
               .HasForeignKey(a => a.UpdatedBy)
               .OnDelete(deleteBehavior: DeleteBehavior.NoAction);



                entity.HasOne(a => a.Deleter)
               .WithMany(a => a.CouponDeletedBy)
               .HasConstraintName("Fk_Coupon_DeletedBy")
               .HasForeignKey(a => a.DeletedBy)
               .OnDelete(deleteBehavior: DeleteBehavior.NoAction);


   






            });
        }

    }
}
