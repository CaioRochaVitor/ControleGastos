using ControleGastos.Interfaces.Applications;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.DTO.Person;

namespace ControleGastos.Application
{
    public class ApplicationPerson(IRepositoryPerson repositoryPerson) : IApplicationPerson
    {
        private readonly IRepositoryPerson _repositoryPerson = repositoryPerson;

        public async Task<List<PersonGetDTO>> GetAllPeople()
        {
            var people = await _repositoryPerson.GetAll();

            return [.. people.Select(x => new PersonGetDTO
            {
                Id = x.Id,
                Name = x.Name,
                DateBirth = x.DateBirth
            })];
        }

        public async Task<PersonGetDTO> GetPersonByIdAsync(long id)
        {
            var person = await _repositoryPerson.GetById(id) ?? throw new Exception("Cadastrado não encontrado");
            return new PersonGetDTO
            {
                Id = person.Id,
                Name = person.Name,
                DateBirth = person.DateBirth
            };
        }

        public async Task AddPersonAsync(PersonCreateDTO person)
        {
            if (string.IsNullOrEmpty(person.Name)) throw new Exception("Campo nome obrigatório.");
            if (person.DateBirth == DateOnly.MinValue) throw new Exception("Campo data de nascimento obrigatório.");

            await _repositoryPerson.AddPerson(new Person
            {
                Name = person.Name,
                DateBirth = person.DateBirth
            });
        }

        public async Task UpdatePersonAsync(PersonUpdateDTO person)
        {
            var entity = await _repositoryPerson.GetById(person.Id) ?? throw new Exception("Cadastrado não encontrado");
            if (string.IsNullOrEmpty(person.Nome)) throw new Exception("Campo nome obrigatório.");
            if (person.DateBirth == DateOnly.MinValue) throw new Exception("Campo data de nascimento obrigatório.");

            entity.Name = person.Nome;
            entity.DateBirth = person.DateBirth;
            await _repositoryPerson.PutPerson(entity);
        }

        public async Task DeletePersonAsync(long id)
        {
            var entity = await _repositoryPerson.GetById(id) ?? throw new Exception("Cadastrado não encontrado");
            await _repositoryPerson.DeletePerson(entity);
        }
    }
}