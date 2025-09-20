using Demo.DataAccess.Models.Shared;

namespace Demo.DataAccess.Data.Configurations
{
    internal class BaseEntityConfigurations<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(D => D.CreatedOn).HasDefaultValueSql("GETDATE()");
            builder.Property(D => D.ModifiedOn).HasComputedColumnSql("GETDATE()");
        }
    }
}
