using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            IEnumerable<Category> result =  _categoriesService.GetAllCategories(pageNumber, pageSize).ToPagedList(); 

            return View(result);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(Category data)
        {
            if (ModelState.IsValid)
            {
                var result = await _categoriesService.AddCategory(data);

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

            var category = await _categoriesService.GetCategoryByID(id);

            return category is not null ? View(category) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Update(Category data)
        {
            if (ModelState.IsValid)
            {
                var result = await _categoriesService.UpdateCategory(data);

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

            var category = await _categoriesService.GetCategoryByID(id);

            return category is not null ? View(category) : NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(Category data)
        {
            var result = await _categoriesService.DeleteCategory(data);

            return result.Succeeded ? RedirectToAction(nameof(Index)) : View(data);
        }
    }
}