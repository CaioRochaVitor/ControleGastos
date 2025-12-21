using ControleGastos.Objects.DTO.Person;

namespace ControleGastos.Interfaces.Applications
{
    public interface IApplicationPerson
    {
        Task<List<PersonGetDTO>> GetAllPeople();
        Task<PersonGetDTO> GetPersonByIdAsync(long id);
        Task AddPersonAsync(PersonCreateDTO person);
        Task UpdatePersonAsync(PersonUpdateDTO person);
        Task DeletePersonAsync(long id);
    }
}