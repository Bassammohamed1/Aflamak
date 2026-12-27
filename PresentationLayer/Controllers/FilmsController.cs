using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.ViewModels;
using System.Security.Claims;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FilmsController : Controller
    {
        private readonly IFilmsService _filmsService;

        public FilmsController(IFilmsService filmsService)
        {
            _filmsService = filmsService;
        }

        private async Task CreateNeededSelectLists()
        {
            var allNeededData = await _filmsService.GetFilmDataForSelectLists();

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
            IEnumerable<Film> result;

            if (sortDate && !sortLikes && !sortLang)
                result = _filmsService.GetFilms(pageNumber, pageSize, null, Keys.Year, true);

            else if (sortLikes && !sortDate && !sortLang)
                result = _filmsService.GetFilms(pageNumber, pageSize, null, Keys.NoOfLikes, true);

            else if (sortLang && !sortLikes && !sortDate)
                result = _filmsService.GetFilms(pageNumber, pageSize, null, Keys.Language, true);

            else
                result = _filmsService.GetFilms(pageNumber, pageSize, null, null, null);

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
        public async Task<IActionResult> Add(FilmDTO film)
        {
            if (ModelState.IsValid)
            {
                var result = await _filmsService.AddFilm(film);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(film);
            }
            else
            {
                return View(film);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var movie = await _filmsService.GetFilmByID(id);

            var languageEnum = (Languages)movie.Language.Value;

            var typeEnum = (ItemType)movie.Type.Value;

            if (movie is null)
                return NotFound();

            var result = new FilmDTO()
            {
                Id = movie.Id,
                Name = movie.Name,
                Description = movie.Description,
                dbImage = movie.dbImage,
                IsSeries = movie.IsSeries,
                PartsNo = movie.PartsNo,
                Root = movie.Root,
                NoOfLikes = movie.NoOfLikes,
                Year = movie.Year,
                Month = movie.Month,
                Type = typeEnum,
                Language = languageEnum,
                CountryId = movie.CountryId,
                ProducerId = movie.ProducerId,
                CategoryId = movie.CategoryId,
                ActorsId = movie.ActorFilms.Select(a => a.ActorId).ToList()
            };

            await CreateNeededSelectLists();

            return View(result);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(FilmDTO film)
        {
            if (ModelState.IsValid)
            {
                var result = await _filmsService.UpdateFilm(film);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(film);
            }
            else
            {
                return View(film);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var movie = await _filmsService.GetFilmByID(id);

            return movie is not null ? View(movie) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Film film)
        {
            var result = await _filmsService.DeleteFilm(film);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(film);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var film = await _filmsService.FilmDetails(id, userID);

            var data = new FilmDetailsVM()
            {
                Film = film.Film,
                HasUserDisliked = film.HasUserDisliked,
                HasUserLiked = film.HasUserLiked,
                RelatedFilms = film.RelatedFilms
            };

            return View(data);
        }

        [AllowAnonymous]
        public async Task<IActionResult> FilmsList(int page = 1, bool isArabic = false, bool isCartoon = false)
        {
            int pageSize = 9;
            bool flag = isArabic || isCartoon;

            var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, null, null, isArabic ? 1 : null, isCartoon ? 3 : 1, null);

            int totalItems = filteredFilms.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var viewModel = new FilmVM
            {
                Films = filteredFilms.ToList(),
                CurrentPage = page,
                TotalPages = totalPages,
                FromHome = flag,
                Arabic = isArabic,
                Cartoon = isCartoon
            };

            await CreateNeededSelectLists();
            CreateLanguagesAndDatesSelecLists();

            return View(viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> LoadMoreFilms(int page, string genre, string country, int? language, int? year, bool isArabic = false, bool isCartoon = false)
        {
            int pageSize = 9;
            bool flag = isArabic || isCartoon;

            var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, genre, country, isArabic ? 1 : language, isCartoon ? 3 : 1, year);

            var viewModel = new FilmVM()
            {
                Films = filteredFilms.ToList(),
                FromHome = flag,
                Arabic = isArabic,
                Cartoon = isCartoon
            };

            return PartialView("_FilmItems", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> LikeFilm(int filmId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _filmsService.LikeFilm(filmId, userId);

            var viewModel = new FilmDetailsVM()
            {
                Film = result.Film,
                RelatedFilms = result.RelatedFilms,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> DislikeFilm(int filmId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _filmsService.DisLikeFilm(filmId, userId);

            var viewModel = new FilmDetailsVM()
            {
                Film = result.Film,
                RelatedFilms = result.RelatedFilms,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }
    }
}