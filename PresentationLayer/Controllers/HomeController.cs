using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.ViewModels;

namespace PresentationLayer.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IFilmsService _filmsService;
        private readonly ITvShowsService _tvShowsService;
        private readonly IEpisodesService _episodesService;
        private readonly ICategoriesService _categoriesService;
        private readonly ICountriesService _countriesService;
        private readonly IActorsService _actorsService;
        private readonly IProducersService _producersService;

        public HomeController(ITvShowsService tvShowsService, IFilmsService filmsService, ICategoriesService categoriesService, ICountriesService countriesService, IEpisodesService episodesService, IActorsService actorsService, IProducersService producersService)
        {
            _tvShowsService = tvShowsService;
            _filmsService = filmsService;
            _categoriesService = categoriesService;
            _countriesService = countriesService;
            _episodesService = episodesService;
            _actorsService = actorsService;
            _producersService = producersService;
        }

        private void CreateCategoriesSelectList()
        {
            var categories = _categoriesService.GetAllCategories(1, int.MaxValue);

            var data = categories.OrderBy(x => x.Name).ToList();
            SelectList List = new SelectList(data, "Id", "Name");

            ViewBag.MyBag3 = List;
        }

        private void CreateCountriesSelectList()
        {
            var countries = _countriesService.GetAllCountries(1, int.MaxValue);

            var data = countries.OrderBy(x => x.Name).ToList();
            SelectList List = new SelectList(data, "Id", "Name");

            ViewBag.MyBag4 = List;
        }

        private void CreateLanguagesAndDatesSelecLists()
        {
            var enumValues1 = Enum.GetValues(typeof(Languages)).Cast<Languages>()
                .Select(e => new { Id = (int)e, Name = e.ToString() }).ToList();

            SelectList enumSelectList1 = new SelectList(enumValues1, "Id", "Name");

            ViewBag.MyBag5 = enumSelectList1;

            var enumValues2 = Enum.GetValues(typeof(ItemType)).Cast<ItemType>()
            .Select(e => new { Id = (int)e, Name = e.ToString() }).ToList();

            SelectList enumSelectList2 = new SelectList(enumValues2, "Id", "Name");

            ViewBag.MyBag6 = enumSelectList2;
        }

        public async Task<IActionResult> Index()
        {
            var MostWatchedFilms = _filmsService.GetFilms(1, 10, null, Keys.NoOfLikes, false);
            var MostWatchedTvShows = _tvShowsService.GetTvShows(1, 10, null, Keys.NoOfLikes, false);
            var RecentEpisodes = await _episodesService.GetRecentEpisodes(1, 30);
            var RecentFilms = _filmsService.GetFilms(1, 10, null, Keys.Year, false);
            var RecentTvShows = _tvShowsService.GetTvShows(1, 10, null, Keys.Year, false);
            var ArabicFilms = await _filmsService.GetFilteredFilms(1, 10, null, null, 1, 1, null);
            var ArabicTvShows = await _tvShowsService.GetFilteredTvShows(1, 10, null, null, 1, null, false);
            var CartoonFilms = await _filmsService.GetFilteredFilms(1, 10, null, null, null, 3, null);
            var RamadanTvShows = await _tvShowsService.GetFilteredTvShows(1, 10, null, null, null, null, true);

            var data = new HomePageVM()
            {
                MostWatchedFilms = MostWatchedFilms,
                MostWatchedTvShows = MostWatchedTvShows,
                RecentEpisodes = RecentEpisodes.Episodes,
                RecentFilms = RecentFilms,
                RecentTvShows = RecentTvShows,
                ArabicFilms = ArabicFilms,
                ArabicTvShows = ArabicTvShows,
                CartoonFilms = CartoonFilms,
                RamadanTvShows = RamadanTvShows
            };
            return View(data);
        }

        public async Task<IActionResult> Recent(int page = 1, bool isFilms = false, bool isTvShows = false)
        {
            int pageSize = 9;
            bool flag = isFilms || isTvShows;

            var combinedItems = isFilms && !isTvShows ? _filmsService.GetFilms(page, pageSize, null, Keys.Year, false).Select(f => new ItemViewModel { Type = "Film", Item = f }).ToList()
                  : isTvShows && !isFilms ? _tvShowsService.GetTvShows(page, pageSize, null, Keys.Year, false).Select(f => new ItemViewModel { Type = "TvShow", Item = f }).ToList()
                  : _filmsService.GetFilms(page, pageSize, null, Keys.Year, false).Select(f => new ItemViewModel { Type = "Film", Item = f })
                  .Concat(_tvShowsService.GetTvShows(page, pageSize, null, Keys.Year, false).Select(t => new ItemViewModel { Type = "TvShow", Item = t })).ToList();

            int totalItems = combinedItems.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var viewModel = new WorksVM()
            {
                Items = combinedItems,
                CurrentPage = page,
                TotalPages = totalPages,
                FromHome = flag,
                Type = isFilms ? 1 : 2,
                Film = isFilms,
                TvShow = isTvShows
            };

            CreateCountriesSelectList();
            CreateCategoriesSelectList();
            CreateLanguagesAndDatesSelecLists();

            return View(viewModel);
        }

        public async Task<IActionResult> LoadMoreRecent(int page, string? genre, string? country, int? language, int? type, bool isFilms = false, bool isTvShows = false)
        {
            int pageSize = 9;
            bool flag = false;
            List<ItemViewModel> combinedItems = new List<ItemViewModel>();

            if (isTvShows && !isFilms)
            {
                var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, genre, country, language, null, false);

                combinedItems = filteredTvShows.Select(f => new ItemViewModel { Type = "TvShow", Item = f }).ToList();
            }
            else if (isFilms && !isTvShows)
            {
                var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, genre, country, language, type, null);

                combinedItems = filteredFilms.Select(t => new ItemViewModel { Type = "Film", Item = t }).ToList();
            }
            else
            {
                var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, genre, country, language, null, false);
                var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, genre, country, language, type, null);

                combinedItems = filteredFilms.Select(f => new ItemViewModel { Type = "Film", Item = f })
                    .Concat(filteredTvShows.Select(t => new ItemViewModel { Type = "TvShow", Item = t })).ToList();
            }

            var viewModel = new WorksVM()
            {
                Items = combinedItems,
                FromHome = flag,
                Film = isFilms,
                TvShow = isTvShows
            };

            return PartialView("_Recent", viewModel);
        }

        public async Task<IActionResult> TopRated(int page = 1, bool isFilms = false, bool isTvShows = false)
        {
            int pageSize = 9;
            bool flag = isFilms || isTvShows;

            var combinedItems = isFilms && !isTvShows ? _filmsService.GetFilms(page, pageSize, null, Keys.NoOfLikes, false).Select(f => new ItemViewModel { Type = "Film", Item = f }).ToList()
                : isTvShows && !isFilms ? _tvShowsService.GetTvShows(page, pageSize, null, Keys.NoOfLikes, false).Select(f => new ItemViewModel { Type = "TvShow", Item = f }).ToList()
                : _filmsService.GetFilms(page, pageSize, null, Keys.NoOfLikes, false).Select(f => new ItemViewModel { Type = "Film", Item = f })
                          .Concat(_tvShowsService.GetTvShows(page, pageSize, null, Keys.NoOfLikes, false).Select(t => new ItemViewModel { Type = "TvShow", Item = t })).ToList();

            int totalItems = combinedItems.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var viewModel = new WorksVM()
            {
                Items = combinedItems,
                CurrentPage = page,
                TotalPages = totalPages,
                FromHome = flag,
                Type = isFilms ? 1 : 2,
                Film = isFilms,
                TvShow = isTvShows
            };

            CreateCountriesSelectList();
            CreateCategoriesSelectList();
            CreateLanguagesAndDatesSelecLists();

            return View(viewModel);
        }

        public async Task<IActionResult> LoadMoreTopRated(int page, string genre, string country, int? language, int? type, bool isFilms = false, bool isTvShows = false)
        {
            int pageSize = 9;
            bool flag = false;
            List<ItemViewModel> combinedItems = new List<ItemViewModel>();

            if (isTvShows && !isFilms)
            {
                var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, genre, country, language, null, false);

                combinedItems = filteredTvShows.Select(ts => new ItemViewModel { Type = "TvShow", Item = ts }).ToList();
            }
            else if (isFilms && !isTvShows)
            {
                var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, genre, country, language, type, null);

                combinedItems = filteredFilms.Select(t => new ItemViewModel { Type = "Film", Item = t }).ToList();
            }
            else
            {
                var filteredTvShows = await _tvShowsService.GetFilteredTvShows(page, pageSize, genre, country, language, null, false);
                var filteredFilms = await _filmsService.GetFilteredFilms(page, pageSize, genre, country, language, type, null);

                combinedItems = filteredFilms.Select(f => new ItemViewModel { Type = "Film", Item = f })
                    .Concat(filteredTvShows.Select(t => new ItemViewModel { Type = "TvShow", Item = t })).ToList();
            }

            var viewModel = new WorksVM()
            {
                Items = combinedItems,
                FromHome = flag,
                Film = isFilms,
                TvShow = isTvShows
            };

            return PartialView("_TopRated", viewModel);
        }

        public IActionResult Filter(string searchString)
        {
            var producers = _producersService.GetProducersForSearch(searchString);

            var actors = _actorsService.GetActorsForSearch(searchString);

            var films = _filmsService.GetFilmsForSearch(searchString);

            var tvshows = _tvShowsService.GetTvShowsForSearch(searchString);

            var viewModel = new SearchVM()
            {
                Producers = producers,
                Actors = actors,
                Films = films,
                TvShows = tvshows
            };

            return View(viewModel);
        }
    }
}