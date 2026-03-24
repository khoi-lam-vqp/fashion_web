using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FashionApp.Frontend.Repositories;

namespace FashionApp.Frontend.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly IWebRepository _webRepo;

        public CategoryMenuViewComponent(IWebRepository webRepo)
        {
            _webRepo = webRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool isSidebar = false)
        {
            var categories = await _webRepo.GetCategoriesAsync();
            ViewBag.IsSidebar = isSidebar;
            return View(categories);
        }
    }
}
