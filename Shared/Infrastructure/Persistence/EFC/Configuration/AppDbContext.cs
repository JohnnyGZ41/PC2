using Practica2.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Practica2.sale.domain.model.aggregates;

namespace Practica2.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
   /// <summary>
   ///     On configuring the database context
   /// </summary>
   /// <remarks>
   ///     This method is used to configure the database context.
   ///     It also adds the created and updated date interceptor to the database context.
   /// </remarks>
   /// <param name="builder">
   ///     The option builder for the database context
   /// </param>
   protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

   /// <summary>
   ///     On creating the database model
   /// </summary>
   /// <remarks>
   ///     This method is used to create the database model for the application.
   /// </remarks>
   /// <param name="builder">
   ///     The model builder for the database context
   /// </param>
   protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Bill>().ToTable("bills");
        builder.Entity<Bill>().HasKey(b => b.Id);
        builder.Entity<Bill>().Property(b => b.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Bill>().Property(b => b.Customer).IsRequired().HasMaxLength(100);
        builder.Entity<Bill>().Property(b => b.ServiceId).IsRequired().HasConversion<int>();
        builder.Entity<Bill>().Property(b => b.Plate).HasMaxLength(10);
        builder.Entity<Bill>().Property(b => b.Emission).IsRequired();
        builder.Entity<Bill>().Property(b => b.Amount).IsRequired();
        builder.Entity<Bill>().Property(b => b.Adviser).IsRequired().HasMaxLength(100);
        builder.Entity<Bill>().OwnsOne(b => b.Invoice, i =>
        {
            i.WithOwner().HasForeignKey("Id");
            i.Property(p => p.SerialNumber).HasColumnName("serial_number").HasMaxLength(10).IsRequired();
            i.Property(p => p.SequentialNumber).HasColumnName("sequential_number").HasMaxLength(10).IsRequired();
        });
        builder.UseSnakeCaseNamingConvention();
    }
}