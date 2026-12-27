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
    public class PartsController : Controller
    {
        private readonly IPartsService _partsService;
        private readonly ITvShowsService _tvShowsService;

        public PartsController(ITvShowsService tvShowsService, IPartsService partsService)
        {
            _tvShowsService = tvShowsService;
            _partsService = partsService;
        }

        public async Task CreateTvShowsSelectList()
        {
            var tvShows = await _tvShowsService.GetAllTvShowsForSelectList();

            SelectList List = new SelectList(tvShows, "Id", "Name");

            ViewBag.MyBag1 = List;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Part> result = _partsService.GetAllParts(pageNumber, pageSize).ToPagedList();

            return View(result);
        }

        public IActionResult Add()
        {
            CreateTvShowsSelectList();
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Part data)
        {
            if (ModelState.IsValid)
            {
                var result = await _partsService.AddPart(data);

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

            var part = await _partsService.GetPartByID(id);

            if (part is null)
                return NotFound();

            CreateTvShowsSelectList();
            return View(part);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Part data)
        {
            if (ModelState.IsValid)
            {
                var result = await _partsService.UpdatePart(data);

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

            var part = await _partsService.GetPartByID(id);

            if (part is null)
                return NotFound();

            CreateTvShowsSelectList();
            return View(part);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Part data)
        {
            if (ModelState.IsValid)
            {
                var result = await _partsService.DeletePart(data);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
            }
            else
            {
                return View(data);
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _partsService.PartDetails(id, userID);

            var viewModel = new PartDetailsVM()
            {
                Part = result.Part,
                Parts = result.Parts,
                Episodes = result.Episodes,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View(viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> LikePart(int partId)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _partsService.LikePart(partId, userID);

            var viewModel = new PartDetailsVM()
            {
                Part = result.Part,
                Parts = result.Parts,
                Episodes = result.Episodes,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> DislikePart(int partId)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _partsService.DisLikePart(partId, userID);

            var viewModel = new PartDetailsVM()
            {
                Part = result.Part,
                Parts = result.Parts,
                Episodes = result.Episodes,
                HasUserLiked = result.HasUserLiked,
                HasUserDisliked = result.HasUserDisliked
            };

            return View("Details", viewModel);
        }
    }
}
