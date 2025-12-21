using ControleGastos.Objects.Enum;

namespace ControleGastos.Objects.DTO.Category
{
    public class CategoryCreateDTO
    {
        public string Description { get; set; }
        public EnumFinality Finality { get; set; }
    }
}