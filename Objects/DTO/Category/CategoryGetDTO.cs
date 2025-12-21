using ControleGastos.Objects.Enum;

namespace ControleGastos.Objects.DTO.Category
{
    public class CategoryGetDTO
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public EnumFinality Finality { get; set; }
        public string FInalityDescription => Finality.GetDescription();
    }
}