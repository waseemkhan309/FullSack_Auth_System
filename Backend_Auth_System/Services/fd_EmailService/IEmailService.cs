namespace Backend_Auth_System.Services.fd_EmailService
{
    public interface IEmailService
    {
        //Task fun_SendOtpEmailAsync(string toEmail, string userName, string otp);
        Task fun_SendWelcomeEmailAsync(string toEmail, string userName);
        //Task fun_SendLoginAlertEmailAsync(string toEmail, string userName, string ipAddress, string dateTime);
        //Task fun_SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken);
    }

}
