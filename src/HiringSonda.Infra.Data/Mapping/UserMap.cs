using HiringSonda.Domain.UserAggregate;
using HiringSonda.Domain.UserAggregate.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace HiringSonda.Infra.Mapping
{
    public class UserMap : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");

            builder.HasKey(x => x.Id);

            builder.Property(e => e.FullName).HasColumnType("varchar(100)").IsRequired();
            builder.Property<DateOnly>(e => e.BirthDate).HasColumnType("date").IsRequired();
            builder.Property(e => e.CPF).HasColumnType("varchar(20)").IsRequired();
            builder.Property(e => e.Email).HasColumnType("varchar(100)").IsRequired();

            builder.HasOne(y => y.AddressUser)
                    .WithOne(z => z.User)
                    .HasPrincipalKey<User>(x => x.Id)
                    .HasForeignKey<Address>(x => x.UserID);

            builder.HasIndex(x => x.CPF)
                .IsUnique()
                .HasDatabaseName("IX_CPF");
        }
    }
}
