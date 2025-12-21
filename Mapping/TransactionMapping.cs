using ControleGastos.Models;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ControleGastos.Mapping
{
    public class TransactionMapping : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> entity)
        {
            entity.ToTable(EnumTables.Transaction.GetTableName());

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName(EnumTables.Transaction.GetNameFieldId());
            entity.Property(e => e.Description).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.Finality).IsRequired().HasColumnType("int");
            entity.Property(e => e.CategoryId).IsRequired().HasColumnName(EnumTables.Category.GetNameFieldId());
            entity.Property(e => e.PersonId).IsRequired().HasColumnName(EnumTables.Person.GetNameFieldId());
            entity.Property(e => e.ReleaseDate).IsRequired().HasColumnType("datetime");

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Transactions)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName($"FK_{EnumTables.Transaction.GetTableName()}_{EnumTables.Category.GetTableName()}");

            entity.HasOne(d => d.Person)
                .WithMany(p => p.Transactions)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName($"FK_{EnumTables.Transaction.GetTableName()}_{EnumTables.Person.GetTableName()}");
        }
    }
}