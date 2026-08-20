namespace EnterpriseHRsystem.Models
{
    public class DashboardViewModel
    {
        public int TotalDepartments { get; set; }
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public required List<DepartmentEmployeeCount> EmployeesByDepartment { get; set; }
    }

    public class DepartmentEmployeeCount
    {
        public required string DepartmentName { get; set; }
        public int EmployeeCount { get; set; }
    }
}
