using ControleGastos.Models;
using ControleGastos.Objects.DTO.Transaction;

namespace ControleGastos.Interfaces.Repositorys
{
    public interface IRepositoryTransaction
    {
        Task<List<Transaction>> GetAll();
        Task<List<TransactionGetDTO>> GetAllDTO();
        Task<Transaction> GetById(long id);
        Task AddTransaction(Transaction Transaction);
        Task PutTransaction(Transaction Transaction);
    }
}