namespace ControleGastos.Objects.DTO.Person
{
    public class PersonUpdateDTO
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public DateOnly DateBirth { get; set; }
    }
}