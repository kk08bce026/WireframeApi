using Microsoft.EntityFrameworkCore;
using WireframeApi.Models;

namespace WireframeApi.Configurations
{
    public static class UserConfiguration
    {
        public static void ConfigureUser(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.FullName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.ICNumber)
                      .IsRequired()
                      .HasMaxLength(12);

                entity.HasIndex(u => u.ICNumber)
                      .IsUnique();

                entity.Property(u => u.PhoneNumber)
                      .IsRequired()
                      .HasMaxLength(15);

                entity.HasIndex(u => u.PhoneNumber)
                      .IsUnique();

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasIndex(u => u.Email)
                      .IsUnique();

                entity.Property(u => u.Role)
                      .HasConversion<string>()
                      .IsRequired();

                entity.Property(u => u.Pin)
                      .HasMaxLength(6)
                      .IsFixedLength();
            });
        }

    }
}
