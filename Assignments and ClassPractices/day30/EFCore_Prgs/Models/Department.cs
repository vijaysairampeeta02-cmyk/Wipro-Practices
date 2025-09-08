namespace EFCoreExample.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }  // PK
        public string Name { get; set; }

        // Navigation property: one department → many employees
        public ICollection<Employee> Employees { get; set; }
    }
}
