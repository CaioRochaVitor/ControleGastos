using ControleGastos.Objects.Enum;

namespace ControleGastos.Objects.DTO.Transaction
{
    public class TransactionCreateDTO
    {
        public string Description { get; set; }
        public decimal Value { get; set; }
        public EnumFinality Finalidade { get; set; }
        public long CategoryId { get; set; }
        public long PersonId { get; set; }
    }
}