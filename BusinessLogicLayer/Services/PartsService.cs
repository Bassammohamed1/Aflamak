using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;

namespace BusinessLogicLayer.Services
{
    public class PartsService : IPartsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PartsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Part> GetPartByID(int id)
        {
            return await _unitOfWork.Parts.Get(id);
        }

        public IEnumerable<Part> GetAllParts(int pageNumber, int pageSize)
        {
            return _unitOfWork.Parts.GetAllPartsWithAllDependencies(pageNumber, pageSize);
        }

        public async Task<Result> AddPart(Part part)
        {
            if (part.clientFile is not null)
            {
                var stream = new MemoryStream();
                await part.clientFile.CopyToAsync(stream);
                part.dbImage = stream.ToArray();

                var addedPart = await _unitOfWork.Parts.Add(part);

                var result = await _unitOfWork.Commit();

                return addedPart is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while adding." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> UpdatePart(Part part)
        {
            if (part.clientFile is not null)
            {
                var stream = new MemoryStream();
                await part.clientFile.CopyToAsync(stream);
                part.dbImage = stream.ToArray();

                var updatedPart = _unitOfWork.Parts.Update(part);

                var result = await _unitOfWork.Commit();

                return updatedPart is not null && result > 0 ? new Result() { Succeeded = true }
                : new Result() { Succeeded = false, Error = "An error ouccered while updating." };
            }

            return new Result() { Succeeded = false, Error = "clientFile is missing." };
        }

        public async Task<Result> DeletePart(Part part)
        {
            var deletedPert = _unitOfWork.Parts.Delete(part);

            var result = await _unitOfWork.Commit();

            return deletedPert is not null && result > 0 ? new Result() { Succeeded = true }
            : new Result() { Succeeded = false, Error = "An error ouccered while deleting." };
        }

        public async Task<PartDetailsDTO> PartDetails(int partID, string? userID)
        {
            var part = await _unitOfWork.Parts.Get(partID);

            if (part is null)
                return new PartDetailsDTO();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == (userID ?? string.Empty) && ui.ItemId == partID);

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(part.TvShowId).ToList();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(part.Id).ToList();

            var data = new PartDetailsDTO()
            {
                Part = part,
                Parts = parts,
                Episodes = episodes,
                HasUserLiked = interaction is null ? false : interaction.IsLiked,
                HasUserDisliked = interaction is null ? false : interaction.IsDisLiked
            };

            return data;
        }

        public async Task<PartDetailsDTO> LikePart(int partID, string userID)
        {
            Part part = new Part();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == partID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = partID,
                    IsLiked = true,
                    IsDisLiked = false
                };
                await _unitOfWork.Interactions.Add(interaction);

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfLikes += 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsLiked = true;
                interaction.IsDisLiked = false;

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfLikes += 1;
                part.NoOfDisLikes -= 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(part.TvShowId).ToList();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(part.Id).ToList();

            var data = new PartDetailsDTO()
            {
                Part = part,
                Parts = parts,
                Episodes = episodes,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return data;
        }

        public async Task<PartDetailsDTO> DisLikePart(int partID, string userID)
        {
            Part part = new Part();

            var interaction = await _unitOfWork.Interactions.GetByPredicate(ui => ui.UserId == userID && ui.ItemId == partID);

            if (interaction == null)
            {
                interaction = new Interaction
                {
                    UserId = userID,
                    ItemId = partID,
                    IsLiked = false,
                    IsDisLiked = true
                };
                await _unitOfWork.Interactions.Add(interaction);

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfDisLikes += 1;
            }
            else if (interaction.IsLiked)
            {
                interaction.IsLiked = false;
                interaction.IsDisLiked = true;

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfDisLikes += 1;
                part.NoOfLikes -= 1;
            }
            else if (interaction.IsDisLiked)
            {
                interaction.IsDisLiked = false;

                part = await _unitOfWork.Parts.GetPartWithAllDependencies(partID);
                part.NoOfDisLikes -= 1;

                _unitOfWork.Interactions.Delete(interaction);
            }

            var result = await _unitOfWork.Commit();

            var parts = _unitOfWork.Parts.GetFilteredPartsByTvShowIdWithAllDependencies(part.TvShowId).ToList();

            var episodes = _unitOfWork.Episodes.GetFilteredEpisodesByPartIdWithAllDependencies(part.Id).ToList();

            var data = new PartDetailsDTO()
            {
                Part = part,
                Parts = parts,
                Episodes = episodes,
                HasUserLiked = interaction.IsLiked,
                HasUserDisliked = interaction.IsDisLiked
            };

            return data;
        }

        public async Task<IEnumerable<Part>> GetAllPartsForSelectList()
        {
            return (await _unitOfWork.Parts.GetAll()).OrderBy(p => p.Name);
        }
    }
}
