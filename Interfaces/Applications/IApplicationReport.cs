
using ControleGastos.Objects.DTO.Report;

namespace ControleGastos.Interfaces.Applications
{
    public interface IApplicationReport
    {
        Task<List<GetTotalTransactionsByPersonDTO>> GetTotalTransactionsByPerson();
        Task<List<GetTotalTransactionsByCategoryDTO>> GetTotalTransactionsByCategory();
    }
}