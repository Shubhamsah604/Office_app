using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeApp.Models;
using OfficeApp.Services.Abstraction;

namespace OfficeApp.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {

        private readonly IDepartmentService _departmentService;

        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(IDepartmentService departmentService, ILogger<DepartmentController> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Fetching all departments for Index view.");

            return View(await _departmentService.GetAllDepartmentAsync());
        }

        public async Task<IActionResult> CreateAsync()
        {
            _logger.LogInformation("Opening to Create Department page.");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateAsync(Department department)
        {
            if (ModelState.IsValid)
            {
                await _departmentService.CreateDepartmentAsync(department);

                _logger.LogInformation("New department created successfully");
                /*code to save the data in the database*/
                return RedirectToAction("Index");
            }
            else
            {
                _logger.LogWarning("Invalid department data submitted.");
                return View(department);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

        public async Task<IActionResult> EditAsync(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (id != department.Id)
            {
                return BadRequest();
            }

            else if (ModelState.IsValid)
            {
               await _departmentService.UpdateDepartmentAsync(department);

                return RedirectToAction("Index");
            }
            else
            {
                return View(department);
            }
        }

        public async Task<IActionResult> DeleteAsync(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }


        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmedAsync(int id)
        {
            await _departmentService.DeleteDepartmentAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}





