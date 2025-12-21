namespace ControleGastos.Objects.DTO.Person
{
    public class PersonGetDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateBirth { get; set; }
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateBirth.Year;

                if (today.Month < DateBirth.Month || (today.Month == DateBirth.Month && today.Day < DateBirth.Day))
                {
                    age--;
                }

                return age;
            }
        }
    }
}