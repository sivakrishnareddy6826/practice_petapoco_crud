using PetaPoco;
namespace practicepetapoco.Entities
{
    [TableName("Employees")]
    [PrimaryKey("EmployeeId", AutoIncrement = true)]
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public int? Age { get; set; }
        public int DepartmentId { get; set; }
    }
}
