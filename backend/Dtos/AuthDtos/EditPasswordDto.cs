


using System.ComponentModel.DataAnnotations;

public class EditPasswordDto
{
    [Required(ErrorMessage ="رمز فعلی ضروری است")]
    [MinLength(8, ErrorMessage ="رمز فعلی باید حداقل 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز فعلی نمی تواند بیشتراز 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز فعلی باید شامل حروف بزرگ , کوچک و یک کاراکتر خاص باشد")]
    public string OldPassword {get; set;} = string.Empty;
    [Required(ErrorMessage ="رمز جدید ضروری است")]
    [MinLength(8, ErrorMessage ="رمز جدید باید حداقل 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز جدید نمی تواند بیشتراز 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز جدید باید شامل حروف بزرگ , کوچک و یک کاراکتر خاص باشد")]
    public string NewPassword {get; set;} = string.Empty;
    [Required(ErrorMessage ="رمز تایید ضروری است")]
    [MinLength(8, ErrorMessage ="رمز تایید باید حداقل 8 کاراکتر باشد")]
    [MaxLength(32, ErrorMessage ="رمز تایید نمی تواند بیشتراز 32 کاراکتر باشد")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,32}$", ErrorMessage ="رمز تایید باید شامل حروف بزرگ , کوچک و یک کاراکتر خاص باشد")]
    public string ConfirmPassword {get; set;} = string.Empty;
}











