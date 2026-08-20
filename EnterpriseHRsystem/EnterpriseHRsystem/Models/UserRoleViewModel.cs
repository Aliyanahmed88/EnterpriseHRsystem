namespace EnterpriseHRsystem.Models
{
    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string CurrentRole { get; set; }
        public bool HasEmployeeProfile { get; set; }
        public bool IsProtected { get; set; }
    }
}