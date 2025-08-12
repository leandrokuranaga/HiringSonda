using HiringSonda.Domain.UserAggregate.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HiringSonda.Infra.Mapping
{
    public class AddressMap : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Address");

            builder.HasKey(x => x.Id);

            builder.Property(e => e.CEP).HasColumnType("varchar(30)").IsRequired();
            builder.Property(e => e.Street).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.Complement).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.Neighborhood).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.City).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.State).HasColumnType("varchar(100)").IsRequired();

            builder.HasIndex(x => x.UserID)
                .IsUnique()
                .HasDatabaseName("IX_UserID");

            builder.HasOne(x => x.User)
                .WithOne(x => x.AddressUser)
                .HasForeignKey<Address>(x => x.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.CEP)
                .IsUnique()
                .HasDatabaseName("IX_CEP");
        }
    }
}

