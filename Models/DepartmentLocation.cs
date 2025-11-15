using System.ComponentModel;

namespace EmployeesCh12.Models
{
    public class DepartmentLocation
    {
        //  Composite Key and Foreign Key
        [DisplayName("Department ID")]
        public int DepartmentID { get; set; }

        // Composite Key and Foreign Key
        [DisplayName("Location ID")]
        public int LocationID { get; set; }

        // Navigation Property
        public Department? Department { get; set; }
        public Location? Location { get; set; }
    }
}
