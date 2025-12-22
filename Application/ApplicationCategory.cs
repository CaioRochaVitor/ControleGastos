using ControleGastos.Interfaces.Applications;
using ControleGastos.Interfaces.Repositorys;
using ControleGastos.Models;
using ControleGastos.Objects.DTO.Category;
using ControleGastos.Objects.DTO.Finality;
using ControleGastos.Objects.Enum;

namespace ControleGastos.Application
{
    public class ApplicationCategory(IRepositoryCategory repositoryCategory) : IApplicationCategory
    {
        private readonly IRepositoryCategory _repositoryCategory = repositoryCategory;

        public async Task<List<CategoryGetDTO>> GetAllCategorys()
        {
            var category = await _repositoryCategory.GetAll();

            return [.. category.Select(x => new CategoryGetDTO
            {
                Id = x.Id,
                Description = x.Description,
                Finality = x.Finality
            })];
        }

        public async Task<CategoryGetDTO> GetCategoryByIdAsync(long id)
        {
            var category = await _repositoryCategory.GetById(id) ?? throw new Exception("Cadastrado não encontrado");
            return new CategoryGetDTO
            {
                Id = category.Id,
                Description = category.Description,
                Finality = category.Finality
            };
        }

        public async Task AddCategoryAsync(CategoryCreateDTO category)
        {
            if (string.IsNullOrEmpty(category.Description)) throw new ArgumentException("Campo descrição obrigatório.");
            if (!(Enum.IsDefined(typeof(EnumFinality), (int)category.Finality))) throw new ArgumentException("Finalidade inválida.");

            await _repositoryCategory.AddCategory(new Category
            {
                Description = category.Description,
                Finality = category.Finality
            });
        }

        public async Task UpdateCategoryAsync(CategoryUpdateDTO category)
        {
            var entity = await _repositoryCategory.GetById(category.Id) ?? throw new Exception("Cadastrado não encontrado");
            if (string.IsNullOrEmpty(category.Description)) throw new Exception("Descriçã obrigatória.");

            entity.Description = category.Description;
            await _repositoryCategory.PutCategory(entity);
        }

        public async Task<List<CategoryGetDTO>> GetCategorysByFinality(EnumFinality finality)
        {
            var categorys = await _repositoryCategory.GetByFinality(finality);
            return [.. categorys.Select(x => new CategoryGetDTO
            {
                Id = x.Id,
                Description = x.Description,
                Finality = x.Finality
            })];
        }

        public async Task<List<FinalityGetDTO>> GetFinalities()
        {
            return await Task.FromResult(new List<FinalityGetDTO>
            {
                new() { Finality = EnumFinality.Revenue, Description = EnumFinality.Revenue.GetDescription() },
                new() { Finality = EnumFinality.Expense, Description = EnumFinality.Expense.GetDescription() },
                new() { Finality = EnumFinality.Both, Description = EnumFinality.Both.GetDescription() }
            });
        }
    }
}