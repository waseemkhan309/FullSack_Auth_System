namespace Backend_Auth_System.Models
{
    public class UserToken
    {
        public Guid UserToken_KeyId { get; set; }

        public string UserToken_AccessToken { get; set; }

        public string UserToken_RefreshToken { get; set; }

        public DateTime UserToken_AccessToken_Expire { get; set; }

        public DateTime UserToken_RefreshToken_Expire { get; set; }

        public DateTime UserToken_CreatedAt { get; set; }

        public DateTime? UserToken_UpdatedAt { get; set; }

        // Foreign Key
        public int UserToken_FK_Id { get; set; }

        public Users User { get; set; }
    }
}
