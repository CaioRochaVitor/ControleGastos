namespace ControleGastos.Models
{
    public class Person
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateBirth { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }
}