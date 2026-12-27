using BusinessLogicLayer.Services.Interfaces;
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
    public class EpisodesController : Controller
    {
        private async Task CreatePartsSelectList()
        {
            var parts = await _partsService.GetAllPartsForSelectList();

            SelectList List = new SelectList(parts, "Id", "Name");

            ViewBag.MyBag1 = List;
        }

        private readonly IEpisodesService _episodesService;
        private readonly IPartsService _partsService;

        public EpisodesController(IEpisodesService episodesService, IPartsService partsService)
        {
            _episodesService = episodesService;
            _partsService = partsService;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Episode> result = _episodesService.GetAllEpisodes(pageNumber, pageSize).ToPagedList();

            return View(result);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Episode data)
        {
            if (ModelState.IsValid)
            {
                var result = await _episodesService.AddEpisode(data);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
            }
            else
            {
                return View(data);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var episode = await _episodesService.GetEpisodeByID(id);

            return episode is not null ? View(episode) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Episode data)
        {
            if (ModelState.IsValid)
            {
                var result = await _episodesService.UpdateEpisode(data);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
            }
            else
            {
                return View(data);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var episode = await _episodesService.GetEpisodeByID(id);

            return episode is not null ? View(episode) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Episode data)
        {
            var result = await _episodesService.DeleteEpisode(data);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Recent(int page = 1)
        {
            var data = await _episodesService.GetRecentEpisodes(page, null);

            var viewModel = new EpisodeVM
            {
                Episodes = data.Episodes,
                CurrentPage = data.CurrentPage,
                TotalPages = data.TotalPages
            };

            return View(viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> LoadMoreEpisodes(int page)
        {
            var data = await _episodesService.LoadMoreEpisodes(page);

            var viewModel = new EpisodeVM { Episodes = data.Episodes };

            return PartialView("_Recent", viewModel);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _episodesService.EpisodeDetails(id, userID);

            var episodeVM = new EpisodeDetailsVM
            {
                Episode = result.Episode,
                Episodes = result.Episodes,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return result is not null ? View(episodeVM) : NotFound();
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> LikeEpisode(int episodeId)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var data = await _episodesService.LikeEpisode(episodeId, userID);

            var viewModel = new EpisodeDetailsVM()
            {
                Episode = data.Episode,
                Episodes = data.Episodes,
                HasUserLiked = data.HasUserLiked,
                HasUserDisliked = data.HasUserDisliked
            };

            return View("Details", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> DisLikeEpisode(int episodeId)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var data = await _episodesService.DisLikeEpisode(episodeId, userID);

            var viewModel = new EpisodeDetailsVM()
            {
                Episode = data.Episode,
                Episodes = data.Episodes,
                HasUserLiked = data.HasUserLiked,
                HasUserDisliked = data.HasUserDisliked
            };


            return View("Details", viewModel);
        }
    }
}