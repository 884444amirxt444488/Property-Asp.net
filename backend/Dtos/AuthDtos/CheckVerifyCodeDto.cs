





using System.ComponentModel.DataAnnotations;

public class CheckVerifyCode
{
    private string _email = string.Empty;
    private string _number = string.Empty;
    private string _code = string.Empty;

    [Required(ErrorMessage ="ایمیل ضروری است")]
    [MinLength(10, ErrorMessage ="حروف ایمیل باید بیشتر از 10 کاراکتر باشند")]
    [MaxLength(200, ErrorMessage ="حروف ایمیل نباید بیشتر از 200 کاراکتر باشند")]
    [EmailAddress(ErrorMessage ="شکل ایمیل نامعتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage ="شکل ایمیل نامعتبر است")]
    public string email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}
    [Required(ErrorMessage ="شماره ضروری است")]
    [StringLength(14, MinimumLength =11, ErrorMessage ="شماره باید بین 12 و 15 عدد باشد")]
    [RegularExpression(@"^09[0-9]{11,14}$", ErrorMessage ="فورمت شماره معتبر نیست")]
    public string number {get => _number; set => _number = value?.Trim() ?? string.Empty;}
    [Required(ErrorMessage ="کد ضروری است")]
    [StringLength(6, MinimumLength =6, ErrorMessage ="کد باید 6 رقم باشد")]
    [RegularExpression(@"^[0-9]{6}$", ErrorMessage ="کد باید شامل 6 عدد باشد")]
    public string code {get => _code; set => _code = value?.Trim() ?? string.Empty;}
    [Required(ErrorMessage ="رمز عبور ضروری است")]
    [MinLength(8, ErrorMessage ="رمز عبور نباید کمتر از 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز عبور نمی تواند بیشتر از 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز عبور باید شامل حروف کوچک, بزرگ, عدد و حروف خاص مثل * باشد")]
    public string NewPassword {get; set;} = string.Empty;
    [Required(ErrorMessage ="رمز تایید ضروری است")]
    [MinLength(8, ErrorMessage ="رمز تایید باید حداقل 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز تایید نمی تواند بیشتراز 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز تایید باید شامل حروف بزرگ , کوچک و یک کاراکتر خاص باشد")]
    public string ConfirmPassword {get; set;} = string.Empty;
}

















