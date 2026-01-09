using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeApp.Models;
using OfficeApp.Services.Abstraction;

namespace OfficeApp.Services.Implementation
{
    public class DepartmentService : IDepartmentService
    {

        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Department> CreateDepartmentAsync(Department department)
        {
            var result = await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            return result.Entity;
        }

        public List<Department> GetAllDepartment()
        {
            return _context.Departments.ToList();
        }

        public async Task<List<Department>> GetAllDepartmentAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        public Department GetDepartmentById(int id)
        {
            return _context.Departments.Find(id);
        }

        public async Task<Department> GetDepartmentByIdAsync(int id)
        {
            return await _context.Departments.FindAsync(id);
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            try
            {
                var result = _context.Departments.Update(department);
                await _context.SaveChangesAsync();

                return result.Entity;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Departments.Any(e => e.Id == department.Id))
                {
                    return null;
                }
                else
                {
                    var result = _context.Departments.Update(department);
                    await _context.SaveChangesAsync();

                    return result.Entity;
                }
            }
        }
        public async Task DeleteDepartmentAsync(int id)
        {
            var result = await _context.Departments.FindAsync(id);
            if (result != null)
            {
                _context.Departments.Remove(result);
                await _context.SaveChangesAsync();
            }
        }
    }
}
