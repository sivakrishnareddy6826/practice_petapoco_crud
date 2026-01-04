using PetaPoco;

namespace practicepetapoco.Entities
{
    [TableName("Departments")]
    [PrimaryKey("DepartmentId", AutoIncrement = true)]
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
    }
}
