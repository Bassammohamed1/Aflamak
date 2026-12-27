using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoriesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Category> GetCategoryByID(int id)
        {
            return await _unitOfWork.Categories.Get(id);
        }

        public IEnumerable<Category> GetAllCategories(int pageNumber, int pageSize)
        {
            return _unitOfWork.Categories.GetAll(pageNumber, pageSize);
        }

        public async Task<Result> AddCategory(Category category)
        {
            var addedCategory = await _unitOfWork.Categories.Add(category);

            var result = await _unitOfWork.Commit();

            return addedCategory is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
        }

        public async Task<Result> UpdateCategory(Category category)
        {
            var updatedCategory = _unitOfWork.Categories.Update(category);

            var result = await _unitOfWork.Commit();

            return updatedCategory is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
        }

        public async Task<Result> DeleteCategory(Category category)
        {
            var deletedCategory = _unitOfWork.Categories.Delete(category);

            var result = await _unitOfWork.Commit();

            return deletedCategory is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }
    }
}