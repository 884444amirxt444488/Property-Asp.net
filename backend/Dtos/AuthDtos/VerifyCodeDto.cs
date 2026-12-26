


using System.ComponentModel.DataAnnotations;

public class VerifyCode
{
    private string _email = string.Empty;
    private string _code = string.Empty;

    [Required(ErrorMessage ="ایمیل ضروری است")]
    [MinLength(4, ErrorMessage ="ایمیل نمی تواند کمتر از 4 رقم باشد")]
    [MaxLength(200, ErrorMessage ="ایمیل نمی تواند بیشتر از 200 کاراکتر باشد")]
    [EmailAddress(ErrorMessage ="شکل ایمیل نامعتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com${4,200}", ErrorMessage ="فورمت ایمیل نامعتبر است")]
    public string Email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}
    [Required(ErrorMessage ="کد ضروری است")]
    [StringLength(6, MinimumLength =6, ErrorMessage ="کد باید شامل 6 عدد باشد")]
    [RegularExpression(@"0-9{6}$", ErrorMessage ="کد باید عدد و شامل 6 کاراکتر باشد")]
    public string Code {get => _code; set => _code = value?.Trim() ?? string.Empty;}




}











