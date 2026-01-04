using PetaPoco;
using practicepetapoco.Data;
using practicepetapoco.Data.Interface;
using practicepetapoco.Entities;
using practicepetapoco.Repository.Interface;

namespace practicepetapoco.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDatabaseFactory _dbFactory;

        public EmployeeRepository(IDatabaseFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            try
            {
                using var db = _dbFactory.Create();

                return await db.SingleOrDefaultAsync<Employee>(
                    EmployeeSql.GetById,
                    new { EmployeeId = id });
            }
            catch (Exception)
            {

                throw;
            }

        }

        public async Task<long> CreateAsync(Employee employee)
        {
            try
            {
                using var db = _dbFactory.Create();
                var val = await db.InsertAsync("Employees", "EmployeeId", employee);

                return Convert.ToInt64(val);
            }
            catch (Exception)
            {

                throw;
            }

        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            try
            {
                using var db = _dbFactory.Create();

                var rows = await db.ExecuteAsync(
                    EmployeeSql.Update,
                    employee);

                return rows > 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var db = _dbFactory.Create();

            var rows = await db.ExecuteAsync(
                EmployeeSql.Delete,
                new { EmployeeId = id });

            return rows > 0;
        }

        // 🔍 Pagination + Search + Sorting
        public async Task<Page<Employee>> GetPagedAsync(int pageNumber, int pageSize, string search, string sortBy, string sortDirection)
        {
            try
            {
                using var db = _dbFactory.Create();

                var offset = (pageNumber - 1) * pageSize;

                //  Sorting whitelist
                sortBy = sortBy?.ToLower() switch
                {
                    "name" => "Name",
                    "age" => "Age",
                    "email" => "Email",
                    _ => "EmployeeId"
                };

                sortDirection =
                    sortDirection?.ToLower() == "desc"
                    ? "DESC"
                    : "ASC";

                // 🔹 Base SQL
                var whereClause = "";
                var args = new List<object>();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    whereClause = "WHERE Name LIKE @0 OR Email LIKE @0";
                    args.Add($"%{search}%");
                }

                // 🔹 Data query
                var dataSql = $@"
                        SELECT *
                        FROM Employees
                        {whereClause}
                        ORDER BY {sortBy} {sortDirection}
                        LIMIT {pageSize} OFFSET {offset};
                    ";

                // 🔹 Count query
                var countSql = $@"
                SELECT COUNT(*)
                FROM Employees
                {whereClause};
            ";

                var items = await db.FetchAsync<Employee>(dataSql, args.ToArray());
                var total = await db.ExecuteScalarAsync<long>(countSql, args.ToArray());

                return new Page<Employee>
                {
                    Items = items,
                    TotalItems = total,
                    CurrentPage = pageNumber,
                    ItemsPerPage = pageSize
                };
            }
            catch (Exception)
            {

                throw;
            }

        }


        // 🔗 JOIN query (Multi-mapping)
        public async Task<EmployeeAndDeparmentDto?> GetEmployeeWithDepartmentAsync(int id)
        {
            using var db = _dbFactory.Create();

            return await db.SingleOrDefaultAsync<EmployeeAndDeparmentDto>(EmployeeSql.EmployeeWithDepartment, id);

        }

        // 🔁 Transaction example
        public async Task CreateEmployeesInTransactionAsync(
            Employee emp1,
            Employee emp2)
        {
            using var db = _dbFactory.Create();
            using var tx = db.GetTransaction();

            await db.InsertAsync("Employees", "EmployeeId", emp1);
            await db.InsertAsync("Employees", "EmployeeId", emp2);

            tx.Complete();
        }

        public Task<List<Employee>> GetAllEmployees()
        {
            try
            {
                using var db = _dbFactory.Create();
                var employees = db.FetchAsync<Employee>(EmployeeSql.GetAllEmployees);

                return employees;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
