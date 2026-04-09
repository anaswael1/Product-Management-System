using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ProductManagmentSystem.Models.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(x => x.UserId);

            builder.Property(x => x.UserName)
                .HasColumnType("VARCHAR")
                .HasMaxLength(25)
                .IsRequired();

            builder.Property(x => x.Password)
                .HasColumnType("VARCHAR")
                .HasMaxLength(25)
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithOne(x => x.Account);

            
        }
    }
}
