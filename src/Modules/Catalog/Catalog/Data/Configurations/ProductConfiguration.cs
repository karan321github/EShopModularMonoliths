
namespace Catalog.Data.Configurations
{
    public class ProductConfiguration: IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).HasMaxLength(200);
            builder.Property(x => x.ImageFileName).HasMaxLength(100);
            builder.Property(x => x.Category).IsRequired();
            builder.Property(x => x.Price).IsRequired();
        }
    }
}
