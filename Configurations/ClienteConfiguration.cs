using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreWiz.Entity;

namespace StoreWiz.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Cliente");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).ValueGeneratedOnAdd();
            builder.Property(u => u.Name).HasMaxLength(100).IsRequired();
            builder.Property(u => u.Email).HasMaxLength(100).IsRequired();
            builder.Property(u => u.Password).HasMaxLength(100).IsRequired();
            builder.Property(u => u.IsActived).IsRequired();
            builder.Property(u => u.Permitions).HasConversion<int>().IsRequired();

            builder.Property(u => u.DataCriacao).IsRequired();
            builder.Property(u => u.DataDesativacao);
            builder.Property(u => u.DataAtualizacao);

        }
    }
}
