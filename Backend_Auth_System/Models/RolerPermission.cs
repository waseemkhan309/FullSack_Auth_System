namespace Backend_Auth_System.Models
{
    public class RolerPermission
    {
        public Guid RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
        public DateTime RolerPermissionCreatedAt {  get; set; } = DateTime.UtcNow;
        public DateTime RolePermissionUpdatedAt { get; set; } = DateTime.UtcNow;    
    } 
}
