using ControleGastos.Models;
using ControleGastos.Objects.DTO.Report;
using ControleGastos.Objects.DTO.Transaction;

namespace ControleGastos.Interfaces.Repositorys
{
    public interface IRepositoryTransaction
    {
        Task<List<TransactionGetDTO>> GetAllDTO();
        Task AddTransaction(Transaction Transaction);
        Task<List<GetTotalTransactionsByPersonDTO>> GetTotalTransactionsByPerson();
        Task<List<GetTotalTransactionsByCategoryDTO>> GetTotalTransactionsByCategory();
    }
}