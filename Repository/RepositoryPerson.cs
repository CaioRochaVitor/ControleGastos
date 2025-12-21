using ControleGastos.Data;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Repository
{
    public class RepositoryPerson(AppDbContext context) : IRepositoryPerson
    {
        private readonly AppDbContext _context = context;

        public Task<List<Person>> GetAll() => _context.Person.ToListAsync();

        public Task<Person> GetById(long id) => _context.Person.FirstOrDefaultAsync(x => x.Id == id);

        public Task AddPerson(Person person)
        {
            _context.Person.Add(person);
            return _context.SaveChangesAsync();
        }

        public Task PutPerson(Person person)
        {
            _context.Person.Update(person);
            return _context.SaveChangesAsync();
        }

        public Task DeletePerson(Person person)
        {
            _context.Person.Remove(person);
            return _context.SaveChangesAsync();
        }
    }
}