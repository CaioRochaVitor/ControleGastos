using ControleGastos.Models;
using ControleGastos.Objects.Enum;

namespace ControleGastos.Interfaces.Repositorys
{
    public interface IRepositoryCategory
    {
        Task<List<Category>> GetAll();
        Task<Category> GetById(long id);
        Task AddCategory(Category Category);
        Task PutCategory(Category Category);
        Task<List<Category>> GetByFinality(EnumFinality finality);
    }
}