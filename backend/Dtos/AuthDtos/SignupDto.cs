


using System.ComponentModel.DataAnnotations;

public class SignupDto
{
    private string _fullname = string.Empty;
    private string _email = string.Empty;
    private string _number = string.Empty;
    private string _address = string.Empty;



    [Required(ErrorMessage ="نام کامل ضروری است")]
    [MinLength(4, ErrorMessage ="نام کامل نباید کمتر از 4 کاراکتر باشد")]
    [MaxLength(150, ErrorMessage ="نام کامل نباید بیشتر از 150 کاراکتر باشد")]
    public string fullname {get => _fullname; set => _fullname = value?.Trim() ?? string.Empty;}
    [Required(ErrorMessage ="ایمیل ضروری است")]
    [MinLength(10, ErrorMessage ="حروف ایمیل باید بیشتر از 10 کاراکتر باشند")]
    [MaxLength(200, ErrorMessage ="حروف ایمیل نباید بیشتر از 200 کاراکتر باشند")]
    [EmailAddress(ErrorMessage ="شکل ایمیل نامعتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage ="شکل ایمیل نامعتبر است")]
    public string email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}
    [Required(ErrorMessage ="رمز عبور ضروری است")]
    [MinLength(8, ErrorMessage ="رمز عبور نباید کمتر از 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز عبور نمی تواند بیشتر از 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز عبور باید شامل حروف کوچک, بزرگ, عدد و حروف خاص مثل * باشد")]
    public string password {get; set;} = string.Empty;
    [Required(ErrorMessage ="شماره ضروری است")]
    [StringLength(14, MinimumLength =11, ErrorMessage ="شماره باید بین 12 و 15 عدد باشد")]
    [RegularExpression(@"^09[0-9]{11,14}$", ErrorMessage ="فورمت شماره معتبر نیست")]
    public string number {get => _number; set => _number = value?.Trim() ?? string.Empty;}
    [RegularExpression(@"^(regular|agent|investor)$", ErrorMessage ="نوع کاربر نامعتبر است")]
    public string user_type {get; set;} = string.Empty;
    [Required(ErrorMessage ="ادرس ضروری است")]
    [MinLength(40, ErrorMessage ="ادرس باید بیشتر از 40 کاراکتر باشد")]
    [MaxLength(1000, ErrorMessage ="ادرس نمی تواند بیشتر از 1000 کاراکتر باشد")]
    public string address {get => _address; set => _address = value?.Trim() ?? string.Empty;}
}











