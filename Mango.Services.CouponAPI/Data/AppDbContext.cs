using System;
using Mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CouponAPI.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions <AppDbContext> options) : base(options){}

		public DbSet<Coupon> coupons { get; set; }
		public DbSet<Prueba> prueba { get; set; }

	//	protected override void OnModelCreating(ModelBuilder modelBuilder)
	//	{
			/**Con esta instrucción podemos hacer un insert**/
			/*
			modelBuilder.Entity<Coupon>().HasData(new Coupon
			{
				CouponId = 1,
				CouponCode = "10FF",
				DiscountAmount = 10,
				MinAmount = 20
			});
			*/

	//	}
    }
}

