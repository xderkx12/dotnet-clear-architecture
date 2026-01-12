using CompanyName.SolutionName.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CompanyName.SolutionName.Infrastructure.Data.Configurations
{
    internal class BaseEntityConfiguration<TEntity, TId> : IEntityTypeConfiguration<TEntity>
        where TEntity : BaseEntity<TId>
        where TId : IComparable<TId>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> modelBuilder)
        {
            modelBuilder.HasKey(e => e.Id);
            modelBuilder.Property(e => e.Id).ValueGeneratedOnAdd();
        }
    }
}
