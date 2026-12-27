using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class CountriesService : ICountriesService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CountriesService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Country> GetCountryByID(int id)
        {
            return await _unitOfWork.Countries.Get(id);
        }

        public IEnumerable<Country> GetAllCountries(int pageNumber, int pageSize)
        {
            return _unitOfWork.Countries.GetAll(pageNumber, pageSize);
        }

        public async Task<Result> AddCountry(Country country)
        {
            var addedCountry = await _unitOfWork.Countries.Add(country);

            var result = await _unitOfWork.Commit();

            return addedCountry is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
        }

        public async Task<Result> UpdateCountry(Country country)
        {
            var updatedCountry = _unitOfWork.Countries.Update(country);

            var result = await _unitOfWork.Commit();

            return updatedCountry is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
        }

        public async Task<Result> DeleteCountry(Country country)
        {
            var deletedCountry = _unitOfWork.Countries.Delete(country);

            var result = await _unitOfWork.Commit();

            return deletedCountry is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }
    }
}
