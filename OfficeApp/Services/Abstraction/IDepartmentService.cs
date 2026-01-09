using OfficeApp.Models;

namespace OfficeApp.Services.Abstraction
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetAllDepartmentAsync();
        Task<Department> GetDepartmentByIdAsync(int id);
        Task<Department> CreateDepartmentAsync(Department department);
        Task <Department> UpdateDepartmentAsync(Department department);
        Task DeleteDepartmentAsync(int id);
       
    }
}
