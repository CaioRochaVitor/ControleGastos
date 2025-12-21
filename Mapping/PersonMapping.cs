using ControleGastos.Models;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGastos.Mapping
{
    public class PersonMapping : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> entity)
        {
            entity.ToTable(EnumTables.Person.GetTableName());

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName(EnumTables.Person.GetNameFieldId());
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DateBirth).IsRequired().HasColumnType("date");
        }
    }
}