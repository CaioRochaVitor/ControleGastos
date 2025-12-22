using ControleGastos.Objects.DTO.Category;
using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.Enum;

namespace ControleGastos.Interfaces.Applications
{
    public interface IApplicationCategory
    {
        Task<List<CategoryGetDTO>> GetAllCategorys();
        Task<CategoryGetDTO> GetCategoryByIdAsync(long id);
        Task AddCategoryAsync(CategoryCreateDTO category);
        Task UpdateCategoryAsync(CategoryUpdateDTO category);
        Task<List<CategoryGetDTO>> GetCategorysByFinality(EnumFinality finality);
        Task<List<FinalityGetDTO>> GetFinalities();
    }
}