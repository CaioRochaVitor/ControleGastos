using ControleGastos.Data;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.DTO.Transaction;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Repository
{
    public class RepositoryTransaction(AppDbContext context) : IRepositoryTransaction
    {
        private readonly AppDbContext _context = context;

        public Task<List<Transaction>> GetAll() => _context.Transaction.ToListAsync();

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

        public Task<Transaction> GetById(long id) => _context.Transaction.FirstOrDefaultAsync(x => x.Id == id);

        public Task AddTransaction(Transaction Transaction)
        {
            _context.Transaction.Add(Transaction);
            return _context.SaveChangesAsync();
        }

        public Task PutTransaction(Transaction Transaction)
        {
            _context.Transaction.Update(Transaction);
            return _context.SaveChangesAsync();
        }
    }
}