using ControleGastos.Models;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGastos.Mapping
{
    public class CategoryMapping : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> entity)
        {
            entity.ToTable(EnumTables.Category.GetTableName());

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName(EnumTables.Category.GetNameFieldId());
            entity.Property(e => e.Description).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Finality).IsRequired().HasColumnType("int");
        }
    }
}