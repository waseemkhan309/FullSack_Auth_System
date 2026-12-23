namespace Backend_Auth_System.Models
{
    public class Permission
    {
        public Guid PermissionId { get; set; }
        public string PermissionName { get; set; }
        public string PermissionDescription { get; set; }
        public DateTime PermissionCreatedAt { get; set; }
        public DateTime PermissionUpdatedAt { get; set; }
    }
}
