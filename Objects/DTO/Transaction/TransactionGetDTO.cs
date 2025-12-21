using ControleGastos.Objects.Enum;

namespace ControleGastos.Objects.DTO.Transaction
{
    public class TransactionGetDTO
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public decimal Value { get; set; }
        public EnumFinality Finality { get; set; }
        public string FinalityDescription { get; set; }
        public long CategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public DateTime ReleaseDate { get; set; }
    }
}