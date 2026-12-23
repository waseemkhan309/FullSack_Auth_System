namespace Backend_Auth_System.Models
{
    public class UserOTP
    {
        public Guid UserOTP_KeyId { get; set; }

        public string UserOTP_Value { get; set; }

        public bool UserOTP_IsUsed { get; set; }

        public DateTime UserOTP_ExpireAt { get; set; }

        public DateTime UserOTP_CreateAt { get; set; }

        public DateTime? UserOTP_UpdatedAt { get; set; }

        // Foreign Key
        public int User_FK_Id { get; set; }

        public Users User { get; set; }
    }
}
