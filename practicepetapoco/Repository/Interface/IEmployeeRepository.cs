using PetaPoco;
using practicepetapoco.Entities;

namespace practicepetapoco.Repository.Interface
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployees();
        Task<Employee> GetByIdAsync(int id);
        Task<long> CreateAsync(Employee employee);
        Task<bool> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);

        Task<Page<Employee>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string search,
            string sortBy,
            string sortDirection);

        Task<EmployeeAndDeparmentDto> GetEmployeeWithDepartmentAsync(int id);

        Task CreateEmployeesInTransactionAsync(
            Employee emp1,
            Employee emp2);
    }
}
