using ControleGastos.Data;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.Enum;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Repository
{
    public class RepositoryCategory(AppDbContext context) : IRepositoryCategory
    {
        private readonly AppDbContext _context = context;

        public Task<List<Category>> GetAll() => _context.Category.ToListAsync();

        public Task<Category> GetById(long id) => _context.Category.FirstOrDefaultAsync(x => x.Id == id);

        public Task AddCategory(Category Category)
        {
            _context.Category.Add(Category);
            return _context.SaveChangesAsync();
        }

        public Task PutCategory(Category Category)
        {
            _context.Category.Update(Category);
            return _context.SaveChangesAsync();
        }

        public Task<List<Category>> GetByFinality(EnumFinality finality) => _context.Category.Where(x => x.Finality == EnumFinality.Both || x.Finality == finality).ToListAsync();
    }
}