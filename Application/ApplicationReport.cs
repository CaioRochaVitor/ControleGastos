using ControleGastos.Interfaces.Applications;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Objects.DTO.Report;

namespace ControleGastos.Application
{
    public class ApplicationReport(IRepositoryTransaction repositoryTransaction) : IApplicationReport
    {
        private readonly IRepositoryTransaction _repositoryTransaction = repositoryTransaction;

        public async Task<List<GetTotalTransactionsByPersonDTO>> GetTotalTransactionsByPerson() => await _repositoryTransaction.GetTotalTransactionsByPerson();

        public async Task<List<GetTotalTransactionsByCategoryDTO>> GetTotalTransactionsByCategory() => await _repositoryTransaction.GetTotalTransactionsByCategory();
    }
}