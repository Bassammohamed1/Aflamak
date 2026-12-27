using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CountriesController : Controller
    {
        private readonly ICountriesService _countriesService;

        public CountriesController(ICountriesService countriesService)
        {
            _countriesService = countriesService;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Country> result = _countriesService.GetAllCountries(pageNumber, pageSize).ToPagedList();

            return View(result);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Country data)
        {
            if (ModelState.IsValid)
            {
                var result = await _countriesService.AddCountry(data);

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

            var country = await _countriesService.GetCountryByID(id);

            return country is not null ? View(country) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Country data)
        {
            if (ModelState.IsValid)
            {
                var result = await _countriesService.UpdateCountry(data);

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

            var country = await _countriesService.GetCountryByID(id);

            return country is not null ? View(country) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Country data)
        {
            var result = await _countriesService.DeleteCountry(data);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
        }
    }
}
