using Microsoft.EntityFrameworkCore;
using DBModel.Models;
using System.Reflection;
using System.Diagnostics;

namespace DBModel
{
    public class ItemsDbContext : DbContext
    {
        public DbSet<ApplicableDiscountsItemHeaders> ApplicableDiscountsItemHeaders { get; set; }
        public DbSet<AppliedDiscounts> AppliedDiscounts { get; set; }
        public DbSet<Currency> Currency { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<DiscountTargets>  DiscountTargets { get; set; }
        public DbSet<DeliveryTypes> DeliveryTypes { get; set; }
        public DbSet<GlobalizationLanguages> GlobalizationLanguages { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemHeader> ItemHeaders { get; set; }
        public DbSet<ItemsOrderQuantity>  ItemsOrderQuantities { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<SellerDiscounts>  SellerDiscounts { get; set; }
        public DbSet<ShippingCarriers>  ShippingCarriers { get; set; }
        public DbSet<ShippingDetails>  ShippingDetails { get; set; }
        public DbSet<UserTransactions> Transactions { get; set; }
        public DbSet<OutsideAttribute> OutsideAttribute { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<VAT>  Vats { get; set; }
        public DbSet<GPCClassificationAttributeJunction> GPCAttributesJunction { get; set;}
        public DbSet<AttributeItemJuction> AttributeItemJuctions { get; set; }
        public DbSet<GPCSelfJunction> GPCJunction { get; set; }
        public DbSet<GPCClassifications> GPCClassification { get; set; }
        public DbSet<AppAdmin> Admins { get; set; }
        public DbSet<Country> Countries { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(
                @"Server=tcp:tdcnkpbarek.database.windows.net,1433;
                Initial Catalog=ItemsDb;
                Persist Security Info=False;
                User ID=nightooi;
                Password=ILSpy7474;
                MultipleActiveResultSets=False;
                Encrypt=True;
                TrustServerCertificate=False;
                Connection Timeout=30;");
            optionsBuilder.EnableSensitiveDataLogging(true);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Seller>()
                .HasMany(x => x.Transactions)
                .WithOne(x => x.Sellers)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasMany(x => x.Transactions)
                .WithOne(x => x.Users)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<ItemHeader>()
                .HasMany(x => x.ApplicableDiscounts)
                .WithOne(x => x.ItemHeader)
                .HasForeignKey("FK_ItemHeaderId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SellerDiscounts>()
                .HasMany(x => x.AppliedDiscounts)
                .WithOne(x => x.SellerDiscounts)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SellerDiscounts>()
                .HasMany(x => x.AppliedDiscounts)
                .WithOne(x => x.SellerDiscounts)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrderDetails>()
                .HasMany(x => x.Discounts)
                .WithOne(x => x.OrderDetails)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<OrderDetails>((e) =>
            {
                e.HasKey(x => x.Id)
                .IsClustered(true);
                e.Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();
            });
            modelBuilder.Entity<GPCSelfJunction>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Child);

            modelBuilder.Entity<GPCSelfJunction>()
                .HasOne(x => x.Child)
                .WithMany(x => x.Parent)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Seller>()
                .HasMany(x => x.ItemHeaders)
                .WithOne(x => x.Sellers)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
