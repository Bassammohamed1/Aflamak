using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.ViewModels;
using System.Security.Claims;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TvShowsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITvShowsService _tvShowsService;

        public TvShowsController(IUnitOfWork unitOfWork, ITvShowsService tvShowsService)
        {
            _unitOfWork = unitOfWork;
            _tvShowsService = tvShowsService;
        }

        private async Task CreateNeededSelectLists()
        {
            var allNeededData = await _tvShowsService.GetTvShowDataForSelectLists();

            var actors = allNeededData.Actors.OrderBy(x => x.Name).ToList();
            var producers = allNeededData.Producers.OrderBy(x => x.Name).ToList();
            var categories = allNeededData.Categories.OrderBy(x => x.Name).ToList();
            var countries = allNeededData.Countries.OrderBy(x => x.Name).ToList();

            SelectList actorsList = new SelectList(actors, "Id", "Name");
            SelectList producersList = new SelectList(producers, "Id", "Name");
            SelectList categoriesList = new SelectList(categories, "Id", "Name");
            SelectList countriesList = new SelectList(countries, "Id", "Name");

            ViewBag.MyBag1 = actorsList;
            ViewBag.MyBag2 = producersList;
            ViewBag.MyBag3 = categoriesList;
            ViewBag.MyBag4 = countriesList;
        }

        private void CreateLanguagesAndDatesSelecLists()
        {
            var enumValues = Enum.GetValues(typeof(Languages))
             .Cast<Languages>().Select(e => new { Id = (int)e, Name = e.ToString() }).ToList();

            SelectList enumSelectList = new SelectList(enumValues, "Id", "Name");

            ViewBag.MyBag5 = enumSelectList;

            List<int> datesList = Enumerable.Range(1950, DateTime.Now.Year - 1950).ToList();

            var dates = datesList.OrderByDescending(x => x)
                .Select(n => new { Value = n, Text = n.ToString() }).ToList();

            ViewBag.MyBag6 = dates;
        }

        public async Task<IActionResult> Index(int? page, bool sortLikes = false, bool sortDate = false, bool sortLang = false)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;
            IEnumerable<TvShow> result;

            if (sortDate && !sortLikes && !sortLang)
                result = _tvShowsService.GetTvShows(pageNumber, pageSize, null, Keys.Year, null);

            else if (sortLikes && !sortDate && !sortLang)
                result = _tvShowsService.GetTvShows(pageNumber, pageSize, null, Keys.NoOfLikes, null);

            else if (sortLang && !sortLikes && !sortDate)
                result = _tvShowsService.GetTvShows(pageNumber, pageSize, null, Keys.Language, null);

            else
                result = _tvShowsService.GetTvShows(pageNumber, pageSize, null, null, null);

            ViewBag.SortLikes = sortLikes;
            ViewBag.SortDate = sortDate;

            return View(result.ToPagedList());
        }

        public async Task<IActionResult> Add()
        {
            await CreateNeededSelectLists();

            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(TvShowDTO tvShow)
        {
            if (ModelState.IsValid)
            {
                var result = await _tvShowsService.AddTvShow(tvShow);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(tvShow);
            }
            else
            {
                return View(tvShow);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var tvShow = await _tvShowsService.GetTvShowByID(id);

            var languageEnum = (Languages)tvShow.Language.Value;

            var typeEnum = (ItemType)tvShow.Type.Value;

            if (tvShow is null)
                return NotFound();

            var result = new TvShowViewModel()
            {
                Id = tvShow.Id,
                Name = tvShow.Name,
                Description = tvShow.Description,
                dbImage = tvShow.dbImage,
                IsSeries = tvShow.IsSeries,
                PartsNo = tvShow.PartsNo,
                NoOfLikes = tvShow.NoOfLikes,
                NoOfDisLikes = tvShow.NoOfDisLikes,
                Year = tvShow.Year,
                Month = tvShow.Month,
                Type = typeEnum,
                Language = languageEnum,
                CountryId = tvShow.CountryId,
                ProducerId = tvShow.ProducerId,
                CategoryId = tvShow.CategoryId,
                ActorsId = tvShow.ActorTvShows.Select(a => a.ActorId).ToList()
            };

            await CreateNeededSelectLists();

            return View(result);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(TvShowDTO tvShow)
        {
            if (ModelState.IsValid)
            {
                var result = await _tvShowsService.UpdateTvShow(tvShow);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(tvShow);
            }
            else
            {
                return View(tvShow);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var movie = await _tvShowsService.GetTvShowByID(id);

            return movie is not null ? View(movie) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(TvShow tvShow)
        {
            var result = await _tvShowsService.DeleteTvShow(tvShow);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(tvShow);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var tvShow = await _tvShowsService.TvShowDetails(id, userID);

            var data = new TvShowDetailsVM()
            {
                TvShow = tvShow.TvShow,
                TvShowParts = tvShow.TvShowParts,
                HasUserDisliked = tvShow.HasUserDisliked,
                HasUserLiked = tvShow.HasUserLiked,
                RelatedTvShows = tvShow.RelatedTvShows
            };

            return View(data);
        }

        [AllowAnonymous]
        public async Task<IActionResult> TvShowsList(int page = 1, bool isArabic = false, bool isRamadan = false)
        {
            int pageSize = 9;
            bool flag = isArabic || isRamadan;

            var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, null, null, isArabic ? 1 : null, null, isRamadan);

            int totalItems = filteredTvShows.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var viewModel = new TvShowVM
            {
                TvShows = filteredTvShows.ToList(),
                CurrentPage = page,
                TotalPages = totalPages,
                FromHome = flag,
                Arabic = isArabic,
                Ramadan = isRamadan
            };

            await CreateNeededSelectLists();
            CreateLanguagesAndDatesSelecLists();

            return View(viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> LoadMoreTvShows(int page, string genre, string country, int? language, int? year, bool isArabic = false, bool isRamadan = false)
        {
            int pageSize = 9;
            bool flag = isArabic || isRamadan;

            var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, genre, country, isArabic ? 1 : language, year, isRamadan);

            var viewModel = new TvShowVM()
            {
                TvShows = filteredTvShows,
                FromHome = flag,
                Arabic = isArabic,
                Ramadan = isRamadan
            };

            return PartialView("_TvShowsItems", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> LikeTvShow(int tvShowId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _tvShowsService.LikeTvShow(tvShowId, userId);

            var viewModel = new TvShowDetailsVM()
            {
                TvShow = result.TvShow,
                RelatedTvShows = result.RelatedTvShows,
                TvShowParts = result.TvShowParts,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> DislikeTvShow(int tvShowId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _tvShowsService.DisLikeTvShow(tvShowId, userId);

            var viewModel = new TvShowDetailsVM()
            {
                TvShow = result.TvShow,
                RelatedTvShows = result.RelatedTvShows,
                TvShowParts = result.TvShowParts,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }
    }
}