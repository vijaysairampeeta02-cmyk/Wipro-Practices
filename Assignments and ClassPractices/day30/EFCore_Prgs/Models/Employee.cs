using System.ComponentModel.DataAnnotations;

namespace EFCoreExample.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }   // PK
        public string Name { get; set; }
        public string Designation { get; set; }

        // ✅ Foreign Key column
        public int DepartmentId { get; set; }

        // ✅ Navigation property
        public Department Department { get; set; }
    }
}
