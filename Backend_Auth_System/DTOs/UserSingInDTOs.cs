using System.ComponentModel.DataAnnotations;

namespace Backend_Auth_System.DTOs
{
    
    public class UserSingInDTOs
    {
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;
        [Required]
        public string UserPassword { get; set; } = string.Empty;
    }
}
