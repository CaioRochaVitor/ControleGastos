using ControleGastos.Objects.Enum;

namespace ControleGastos.Models
{
    public class Transaction
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public decimal Value { get; set; }
        public EnumFinality Finality { get; set; }
        public long CategoryId { get; set; }
        public long PersonId { get; set; }
        public DateTime ReleaseDate { get; set; }

        public Category Category { get; set; }
        public Person Person { get; set; }
    }
}