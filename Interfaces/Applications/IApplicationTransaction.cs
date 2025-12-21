using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.DTO.Transaction;

namespace ControleGastos.Interfaces.Applications
{
    public interface IApplicationTransaction
    {
        Task<List<FinalityGetDTO>> GetFinalitiesForTransaction();
        Task<List<TransactionGetDTO>> GetAllTransactions();
        Task AddTransactionAsync(TransactionCreateDTO transaction);
    }
}