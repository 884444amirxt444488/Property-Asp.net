


using System.ComponentModel.DataAnnotations;

public class LoginDto
{
    private string _email = string.Empty;


    [Required(ErrorMessage ="ایمیل ضروری است")]
    [MinLength(10, ErrorMessage ="ایمیل نمی تواند کمتر از 10 کاراکتر باشد")]
    [MaxLength(200, ErrorMessage ="ایمیل نمی تواند بیشتر از 200 کاراکتر باشد")]
    [EmailAddress(ErrorMessage ="شکل ایمیل نا معتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail.com{10,200}", ErrorMessage ="شکل ایمیل نامعتبر است")]
    public string Email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}
    [Required(ErrorMessage ="پسورد ضروری است")]
    [MinLength(8, ErrorMessage ="رمز عبور نمی تواند کمتر از 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز عبور نمی تواند بیشتر از 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز عبور باید شامل حروف کوچک, بزرگ, عدد و حروف خاص مثل * باشد")]
    public string Password {get; set;} = string.Empty;
}





