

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
                Text = $"""
                    <!DOCTYPE html>
                        <html lang="fa" dir="rtl">
                        <body style="
                            margin: 0;
                            padding: 20px;
                            background-color: #f3f4f6;
                            font-family: Tahoma, Arial, sans-serif;
                            direction: rtl;
                        ">

                            <table width="100%" cellpadding="0" cellspacing="0"
                                style="background-color: #f3f4f6;">
                                <tr>
                                    <td align="center">

                                        <table width="500" cellpadding="0" cellspacing="0"
                                            style="
                                                max-width: 500px;
                                                width: 100%;
                                                background-color: #ffffff;
                                                border-radius: 12px;
                                                text-align: center;
                                                padding: 20px;
                                            ">

                                            <tr>
                                                <td>
                                                    <h2 style="
                                                        background-color: #2929a5;
                                                        color: white;
                                                        padding: 18px;
                                                        border-radius: 8px;
                                                    ">
                                                        PROPERTIES
                                                    </h2>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <p>درود!</p>

                                                    <p>
                                                        این کد را در اختیار هیچ کسی قرار ندهید.
                                                    </p>

                                                    <h2 style="
                                                        color: #2929a5;
                                                        background-color: #f0f0ff;
                                                        padding: 15px;
                                                        border-radius: 8px;
                                                        direction: ltr;
                                                    ">
                                                        {Code}
                                                    </h2>

                                                    <p style="color: #777;">
                                                        این کد به مدت 10 دقیقه معتبر است.
                                                    </p>
                                                </td>
                                            </tr>

                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </body>
                        </html>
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
    public async Task ChangePassEmail(string Email, string Code)
    {
        string Username = _configuration["EmailService:Username"] ?? throw new InvalidOperationException("Username not found");
        string Password = _configuration["EmailService:Password"] ?? throw new InvalidOperationException("Password not found");

        var Client = new MimeMessage();

        Client.From.Add(new MailboxAddress("Properties", Username));
        Client.To.Add(MailboxAddress.Parse(Email));

        Client.Subject = "Change your pass";

        Client.Body = new TextPart("html")
        {
            Text = $"""
                <!DOCTYPE html>
                        <html lang="fa" dir="rtl">
                        <body style="
                            margin: 0;
                            padding: 20px;
                            background-color: #f3f4f6;
                            font-family: Tahoma, Arial, sans-serif;
                            direction: rtl;
                        ">

                            <table width="100%" cellpadding="0" cellspacing="0"
                                style="background-color: #f3f4f6;">
                                <tr>
                                    <td align="center">

                                        <table width="500" cellpadding="0" cellspacing="0"
                                            style="
                                                max-width: 500px;
                                                width: 100%;
                                                background-color: #ffffff;
                                                border-radius: 12px;
                                                text-align: center;
                                                padding: 20px;
                                            ">

                                            <tr>
                                                <td>
                                                    <h2 style="
                                                        background-color: #2929a5;
                                                        color: white;
                                                        padding: 18px;
                                                        border-radius: 8px;
                                                    ">
                                                        PROPERTIES
                                                    </h2>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <p>درود!</p>

                                                    <p>
                                                        این کد را در اختیار هیچ کسی قرار ندهید.
                                                    </p>

                                                    <h2 style="
                                                        color: #2929a5;
                                                        background-color: #f0f0ff;
                                                        padding: 15px;
                                                        border-radius: 8px;
                                                        direction: ltr;
                                                    ">
                                                        {Code}
                                                    </h2>

                                                    <p style="color: #777;">
                                                        این کد به مدت 10 دقیقه معتبر است.
                                                    </p>
                                                </td>
                                            </tr>

                                        </table>

                                    </td>
                                </tr>
                            </table>

                        </body>
                        </html>
            """
        };

        await using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            "smtp.gmail.com",
            587,
            SecureSocketOptions.StartTls
        );


        await smtp.AuthenticateAsync(Username, Password);
        await smtp.SendAsync(Client);
        await smtp.DisconnectAsync(true);
    } 
}














