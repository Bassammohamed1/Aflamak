using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.ViewModels;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ActorsController : Controller
    {
        private readonly IActorsService _actorsService;

        public ActorsController(IActorsService actorsService)
        {
            _actorsService = actorsService;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Actor> result = _actorsService.GetAllActors(pageNumber, pageSize).ToPagedList();

            return View(result);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Actor actor)
        {
            if (ModelState.IsValid)
            {
                var result = await _actorsService.AddActor(actor);

                return result.Succeeded ? RedirectToAction(nameof(Index))
                    : View(actor);
            }

            return View(actor);
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var actor = await _actorsService.GetActorByID(id);

            return actor is not null ? View(actor) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Actor actor)
        {
            if (ModelState.IsValid)
            {
                var result = await _actorsService.UpdateActor(actor);

                return result.Succeeded ? RedirectToAction(nameof(Index))
                    : View(actor);
            }

            return View(actor);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var actor = await _actorsService.GetActorByID(id);

            return actor is not null ? View(actor) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Actor actor)
        {
            var result = await _actorsService.DeleteActor(actor);

            return result.Succeeded ? RedirectToAction(nameof(Index))
                : View(actor);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var result = await _actorsService.GetActorDetails(id);

            var data = new PersonDetailsVM<Actor>()
            {
                Person = result.Person,
                Works = result.Works
            };

            return data is not null ? View(data) : NotFound();
        }
    }
}
