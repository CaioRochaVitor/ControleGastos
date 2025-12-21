using ControleGastos.Objects.Enum;

namespace ControleGastos.Models
{
    public class Category
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public EnumFinality Finality { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }
}