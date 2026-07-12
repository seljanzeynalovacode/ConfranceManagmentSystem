namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IEmailSenderService
{
    public Task SendEmailAsync(string toEmail, string Content);
   
}
 