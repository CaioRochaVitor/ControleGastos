namespace ControleGastos.Objects.DTO.Report
{
    public class GetTotalTransactionsByCategoryDTO
    {
        public long CategoryId { get; set; }
        public string CategoryDescription { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Ballance => TotalRevenue - TotalExpense;
    }
}