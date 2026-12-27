using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.ViewModels;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProducersController : Controller
    {
        private readonly IProducersService _producersService;

        public ProducersController(IProducersService producersService)
        {
            _producersService = producersService;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Producer> result = _producersService.GetAllProducers(pageNumber, pageSize).ToPagedList();

            return View(result);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Producer producer)
        {
            if (ModelState.IsValid)
            {
                var result = await _producersService.AddProducer(producer);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(producer);
            }
            else
            {
                return View(producer);
            }
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var producer = await _producersService.GetProducerByID(id);

            return producer is not null ? View(producer) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Producer producer)
        {
            if (ModelState.IsValid)
            {
                var result = await _producersService.UpdateProducer(producer);

                return result.Succeeded ? RedirectToAction(nameof(Index)) : View(producer);
            }
            else
            {
                return View(producer);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var producer = await _producersService.GetProducerByID(id);

            return producer is not null ? View(producer) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Producer producer)
        {
            var result = await _producersService.DeleteProducer(producer);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(producer);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than zero.");

            var producer = await _producersService.ProducerDetails(id);

            var viewModel = new PersonDetailsVM<Producer>()
            {
                Person = producer.Person,
                Works = producer.Works
            };

            return View(viewModel);
        }
    }
}
