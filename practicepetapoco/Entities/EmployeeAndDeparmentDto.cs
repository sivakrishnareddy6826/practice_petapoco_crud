namespace practicepetapoco.Entities
{
    public class EmployeeAndDeparmentDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
