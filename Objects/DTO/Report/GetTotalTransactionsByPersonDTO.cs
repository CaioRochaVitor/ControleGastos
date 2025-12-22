namespace ControleGastos.Objects.DTO.Report
{
    public class GetTotalTransactionsByPersonDTO
    {
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Ballance => TotalRevenue - TotalExpense;
    }
}