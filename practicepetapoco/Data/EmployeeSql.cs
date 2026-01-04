namespace practicepetapoco.Data
{
    public static class EmployeeSql
    {
        public const string GetById = @"
        SELECT *
        FROM Employees
        WHERE EmployeeId = @EmployeeId;
        ";

        public const string GetAllEmployees = @"
        SELECT * FROM Employees;";

        public const string Insert = @"
        INSERT INTO Employees (Name, Email, Age, Department)
        VALUES (@Name, @Email, @Age, @Department);
        ";

        public const string Update = @"
        UPDATE Employees
        SET Name = @Name,
            Email = @Email,
            Age = @Age,
            DepartmentId = @DepartmentId
        WHERE EmployeeId = @EmployeeId;
        ";

        public const string Delete = @"
        DELETE FROM Employees
        WHERE EmployeeId = @EmployeeId;
        ";

        public const string PagedBase = @"
        SELECT *
        FROM Employees
        /**where**/
        /**orderby**/
        ";

        // JOIN example
        public const string EmployeeWithDepartment = @"
            SELECT
                e.EmployeeId, e.Name, e.Email, e.Age, e.DepartmentId,
                d.DepartmentId, d.DepartmentName
            FROM Employees e
            INNER JOIN Departments d
                ON e.DepartmentId = d.DepartmentId
            WHERE e.EmployeeId = @0;
         ";
    }

}
