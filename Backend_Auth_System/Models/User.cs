namespace Backend_Auth_System.Models
{
    public class User
    {
       public int User_KeyId {  get; set; }
       public string User_Name { get; set; } 
       public string User_Email { get; set; } 
       public string User_Phone {  get; set; } 
       public string User_HashPassword { get; set; }
       public bool User_IsEmailVerified {  get; set; }
       public bool User_IsPhoneVerified {  get; set; }
       public bool User_IsActive {  get; set; }
       public string User_VerifiedBy {  get; set; }
       public DateTime User_CreateAt { get; set; } 
       public DateTime User_UpdatedAt {  get; set; }

        // Navigation Properties
        public ICollection<UserOTP> UserOTPs { get; set; }
        public ICollection<UserToken> UserTokens { get; set; }
    }
}
