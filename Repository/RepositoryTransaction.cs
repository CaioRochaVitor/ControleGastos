using ControleGastos.Data;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.DTO.Report;
using ControleGastos.Objects.DTO.Transaction;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Repository
{
    public class RepositoryTransaction(AppDbContext context) : IRepositoryTransaction
    {
        private readonly AppDbContext _context = context;

        public Task<List<TransactionGetDTO>> GetAllDTO()
        {
            var query = from transaction in _context.Transaction
                        join category in _context.Category on transaction.CategoryId equals category.Id
                        join person in _context.Person on transaction.PersonId equals person.Id
                        select new TransactionGetDTO
                        {
                            Id = transaction.Id,
                            Description = transaction.Description,
                            Value = transaction.Value,
                            Finality = transaction.Finality,
                            FinalityDescription = transaction.Finality.GetDescription(),
                            CategoryId = category.Id,
                            CategoryDescription = category.Description,
                            PersonId = person.Id,
                            PersonName = person.Name,
                            ReleaseDate = transaction.ReleaseDate
                        };

            return query.ToListAsync();
        }

        public Task AddTransaction(Transaction Transaction)
        {
            _context.Transaction.Add(Transaction);
            return _context.SaveChangesAsync();
        }

        public Task<List<GetTotalTransactionsByPersonDTO>> GetTotalTransactionsByPerson()
        {
            var query = from transaction in _context.Transaction
                        join person in _context.Person on transaction.PersonId equals person.Id
                        group transaction by new { transaction.PersonId, person.Name } into g
                        select new GetTotalTransactionsByPersonDTO
                        {
                            PersonId = g.Key.PersonId,
                            PersonName = g.Key.Name,
                            TotalRevenue = g.Where(x => x.Finality == EnumFinality.Revenue).Sum(x => x.Value),
                            TotalExpense = g.Where(x => x.Finality == EnumFinality.Expense).Sum(x => x.Value)
                        };

            return query.ToListAsync();
        }

        public Task<List<GetTotalTransactionsByCategoryDTO>> GetTotalTransactionsByCategory()
        {
            var query = from transaction in _context.Transaction
                        join category in _context.Category on transaction.CategoryId equals category.Id
                        group transaction by new { transaction.CategoryId, category.Description } into g
                        select new GetTotalTransactionsByCategoryDTO
                        {
                            CategoryId = g.Key.CategoryId,
                            CategoryDescription = g.Key.Description,
                            TotalRevenue = g.Where(x => x.Finality == EnumFinality.Revenue).Sum(x => x.Value),
                            TotalExpense = g.Where(x => x.Finality == EnumFinality.Expense).Sum(x => x.Value)
                        };

            return query.ToListAsync();
        }
    }
}