using ControleGastos.Models;

namespace ControleGastos.Interfaces.Repositorys
{
    public interface IRepositoryPerson
    {
        Task<List<Person>> GetAll();
        Task<Person> GetById(long id);
        Task AddPerson(Person person);
        Task PutPerson(Person person);
        Task DeletePerson(Person person);
    }
}