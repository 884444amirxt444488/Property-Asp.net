


using System.ComponentModel.DataAnnotations;

public class ChangePasswordDto
{
    private string _email = string.Empty;
    private string _number = string.Empty;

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
}





