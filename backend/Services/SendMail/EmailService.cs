

using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;

public class SendMail
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SendMail> _logger;
    public SendMail(IConfiguration configuration, ILogger<SendMail> logger)
    {
        this._configuration = configuration;
        this._logger = logger;
    }

    public async Task SendEmail(string Email, string Code)
    {
        try
        {
            string Username = _configuration["EmailService:Username"] ?? throw new InvalidOperationException("Username in EmailService not found");
            string Password = _configuration["EmailService:Password"] ?? throw new InvalidOperationException("Password in EmailService is not found");

            var Client = new MimeMessage();

            Client.From.Add(new MailboxAddress("Properties", Username));
            Client.To.Add(MailboxAddress.Parse(Email));

            Client.Subject = "کد برای تایید ایمیل شما";

            Client.Body = new TextPart("html")
            {
                Text = """
                    <div style="display: flex;
                    justify-content: center;
                    align-items: center;
                    flex-direction: column;
                    background-color: rgb(250, 249, 249);
                    color: rgb(8, 8, 8);
                    border-radius: 10px;
                    width: 80%;
                    margin: 0 auto;
                    padding: 5px 0;
                    line-height: 10px;
                    box-shadow: 0 0 10px black;">
                        <h3 style="background: linear-gradient(
                            45deg,
                            rgb(0, 0, 255),
                            rgb(143, 0, 0)
                        );
                        padding: 10px;
                        color: white;
                        border-radius: 5px;">****PROPERTIES****</h3>
                        <hr style="width: 99%"/>
                        <p>درورد</p>
                        <p>این کد را در اختیار هیچ کسی قرار ندهید</p>
                        <p>این کد را کپی کنید تا ایمیل شما توسط سیستم تایید شود</p>
                        <h4>Code: 123456</h4>
                        <a href="" target="_blank">برگشت به سایت</a>
                    </div> 
                """
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(Username, Password);

            await smtp.SendAsync(Client);

            await smtp.DisconnectAsync(true);
        }
        catch (Exception Er)
        {
            _logger.LogError(Er, "مشکلی در ارسال ایمیل بوجود امد");
            throw;
        }
    } 
}















