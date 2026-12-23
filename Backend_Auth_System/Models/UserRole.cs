namespace Backend_Auth_System.Models
{
    public class UserRole
    {
        public Guid UserRoleId { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public string UserId { get; set; }
        public Users User { get; set; }

    }
}
