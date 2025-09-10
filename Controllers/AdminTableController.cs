using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.Tables;

namespace RestaurantMVC.Controllers
{
    [Authorize]
    public class AdminTableController : Controller
    {
        private readonly ITableService _tableService;
        public AdminTableController(ITableService tableService)
        {
            _tableService = tableService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tables = await _tableService.GetAllTablesAsync();
            return View(tables);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTableVM());
        }
        [HttpPost]
        public async Task <IActionResult> Create(CreateTableVM model)
        {
            if(!ModelState.IsValid)
                return View(model);
            var success = await _tableService.CreateTableAsync(model);
            if(success)
            {
                TempData["SuccessMessage"] = "Table created successfully";
                return RedirectToAction("Index", "AdminTable");
            }
            ModelState.AddModelError("", "Failed to create table");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var table = await _tableService.GetTableAsync(id);
            if(table == null)
            {
                return NotFound();
            }
            var editModel = new EditTableVM
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                SeatingCapacity = table.SeatingCapacity,
                IsAvailable = table.IsAvailable
            };
            return View(editModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditTableVM model)
        {
            if(!ModelState.IsValid)
                return View(model);
            var success = await _tableService.UpdateTableAsync(id, model);
            if(success)
            {
                TempData["SuccessMessage"] = "Table updated successfully";
                return RedirectToAction("Index", "AdminTable");
            }
            ModelState.AddModelError("", "Failed to update table");
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _tableService.DeleteTableAsync(id);
            if(success)
            {
                TempData["SuccessMessage"] = "Table deleted successfully";
                return RedirectToAction("Index", "AdminTable");
            }
            ModelState.AddModelError("", "Failed to delete table");
            return RedirectToAction("Index", "AdminTable");
        }

    }
}
