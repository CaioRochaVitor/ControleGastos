using ControleGastos.Interfaces.Applications;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.DTO.Transaction;
using ControleGastos.Objects.Enum;

namespace ControleGastos.Application
{
    public class ApplicationTransaction(
        IRepositoryTransaction repositoryTransaction,
        IRepositoryCategory repositoryCategory,
        IRepositoryPerson repositoryPerson) : IApplicationTransaction
    {
        private readonly IRepositoryTransaction _repositoryTransaction = repositoryTransaction;
        private readonly IRepositoryCategory _repositoryCategory = repositoryCategory;
        private readonly IRepositoryPerson _repositoryPerson = repositoryPerson;

        public async Task<List<FinalityGetDTO>> GetFinalitiesForTransaction()
        {
            return await Task.FromResult(new List<FinalityGetDTO>
            {
                new() { Finality = EnumFinality.Revenue, Description = EnumFinality.Revenue.GetDescription() },
                new() { Finality = EnumFinality.Expense, Description = EnumFinality.Expense.GetDescription() }
            });
        }

        public async Task<List<TransactionGetDTO>> GetAllTransactions() => await _repositoryTransaction.GetAllDTO();

        public async Task AddTransactionAsync(TransactionCreateDTO transaction)
        {
            if (string.IsNullOrEmpty(transaction.Description)) throw new Exception("Descrição obrigatória");
            if (transaction.Value <= 0) throw new Exception("Valor da transação inválido");
            var category = await _repositoryCategory.GetById(transaction.CategoryId) ?? throw new Exception("Categoria não encontrada");
            if (category.Finality != EnumFinality.Both && category.Finality != transaction.Finalidade) throw new Exception("Categoria selecionada inválida para a operação");
            var person = await _repositoryPerson.GetById(transaction.PersonId) ?? throw new Exception("Pessoa não encontrada");
            if (!PersonIsAdult(person.DateBirth) && transaction.Finalidade == EnumFinality.Revenue) throw new Exception("Essa pessoa não pode ter lançamento de receita");

            await _repositoryTransaction.AddTransaction(new Transaction
            {
                Description = transaction.Description,
                Value = transaction.Value,
                Finality = transaction.Finalidade,
                CategoryId = transaction.CategoryId,
                PersonId = transaction.PersonId,
                ReleaseDate = DateTime.Now
            });
        }

        private static bool PersonIsAdult(DateOnly dateBirth)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dateBirth.Year;
            if (dateBirth > today.AddYears(-age)) age--;
            return age >= 18;
        }
    }
}