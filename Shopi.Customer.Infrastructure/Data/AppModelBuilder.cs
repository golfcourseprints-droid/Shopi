using Microsoft.EntityFrameworkCore;
using Shopi.Core.Security;
using Shopi.Customer.Domain.Entities;

namespace Shopi.Customer.Infrastructure.Data;

public static class AppModelBuilder
{
    public static void AddModels(ModelBuilder mb)
    {
        var encryptedConverter = new EncryptedStringConverter();

        mb.Entity<AppCustomer>(entity =>
        {
            entity.HasMany(c => c.Addresses).WithOne(a => a.AppCustomer).HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(c => c.Email).HasColumnType("varchar(100)");

            // Encrypt Document (CPF/CNPJ) at rest
            entity.Property(c => c.Document).HasColumnType("varchar(512)").HasConversion(encryptedConverter);

            entity.HasIndex(c => c.UserId).IsUnique();

            entity.Property(a => a.Name).IsRequired().HasColumnType("varchar(50)");
        });

        mb.Entity<Address>(entity =>
        {
            // Encrypt sensitive address fields at rest
            entity.Property(a => a.Street).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
            entity.Property(a => a.ZipCode).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
            entity.Property(a => a.City).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
            entity.Property(a => a.State).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
            entity.Property(a => a.District).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
            entity.Property(a => a.Complement).HasColumnType("varchar(512)").HasConversion(encryptedConverter);
        });
    }
}
