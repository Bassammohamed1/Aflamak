using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class ProducersService : IProducersService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProducersService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Producer> GetProducerByID(int id)
        {
            return await _unitOfWork.Producers.Get(id);
        }

        public IEnumerable<Producer> GetAllProducers(int pageNumber, int pageSize)
        {
            return _unitOfWork.Producers.GetAll(pageNumber, pageSize);
        }

        public async Task<Result> AddProducer(Producer producer)
        {
            if (producer.clientFile != null)
            {
                var stream = new MemoryStream();
                await producer.clientFile.CopyToAsync(stream);
                producer.dbImage = stream.ToArray();

                var addedProducer = await _unitOfWork.Producers.Add(producer);

                var result = await _unitOfWork.Commit();

                return addedProducer is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> UpdateProducer(Producer producer)
        {
            if (producer.clientFile != null)
            {
                var stream = new MemoryStream();
                await producer.clientFile.CopyToAsync(stream);
                producer.dbImage = stream.ToArray();

                var updatedProducer = _unitOfWork.Producers.Update(producer);

                var result = await _unitOfWork.Commit();

                return updatedProducer is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> DeleteProducer(Producer producer)
        {
            var deletedProducer = _unitOfWork.Producers.Delete(producer);

            var result = await _unitOfWork.Commit();

            return deletedProducer is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public IQueryable<Producer> GetProducersForSearch(string key)
        {
            var result = _unitOfWork.Producers.GetAllByPredicate(a => a.Name.ToLower().Contains(key.ToLower())
            || a.AnotherLangName.ToLower().Contains(key.ToLower()));

            return result.Any() ? result : Enumerable.Empty<Producer>().AsQueryable();
        }

        public async Task<PersonDetailsDTO<Producer>> ProducerDetails(int id)
        {
            var producer = await _unitOfWork.Producers.Get(id);

            if (producer is null)
                throw new NullReferenceException();

            var films = _unitOfWork.Films.GetAllByPredicate(f => f.ProducerId == producer.Id).ToList();

            var tvShows = _unitOfWork.TvShows.GetAllByPredicate(ts => ts.ProducerId == producer.Id).ToList();

            var works = films.Select(f => new ItemDTO { Type = "Film", Item = f }).
                Concat(tvShows.Select(t => new ItemDTO { Type = "TvShow", Item = t })).ToList();

            var data = new PersonDetailsDTO<Producer>()
            {
                Person = producer,
                Works = works
            };

            return data;
        }
    }
}