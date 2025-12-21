using ControleGastos.Objects.Enum;

namespace ControleGastos.Objects.DTO.Finality
{
    public class FinalityGetDTO
    {
        public EnumFinality Finality { get; set; }
        public string Description { get; set; }
    }
}