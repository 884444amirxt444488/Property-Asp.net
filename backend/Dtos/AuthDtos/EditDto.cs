


using System.ComponentModel.DataAnnotations;
using Microsoft.OpenApi;

public class EditUserDto : IValidatableObject
{
    private string _fullname = string.Empty;
    private string _email = string.Empty;
    private string _number = string.Empty;
    private string _address = string.Empty;

    [MinLength(4, ErrorMessage ="نام کامل نباید کمتر از 4 کاراکتر باشد")]
    [MaxLength(150, ErrorMessage ="نام کامل نباید بیشتر از 150 کاراکتر باشد")]
    public string fullname {get => _fullname; set => _fullname = value?.Trim() ?? string.Empty;}
    [MinLength(10, ErrorMessage ="حروف ایمیل باید بیشتر از 10 کاراکتر باشند")]
    [MaxLength(200, ErrorMessage ="حروف ایمیل نباید بیشتر از 200 کاراکتر باشند")]
    [EmailAddress(ErrorMessage ="شکل ایمیل نامعتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage ="شکل ایمیل نامعتبر است")]
    public string email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}
    [StringLength(14, MinimumLength =11, ErrorMessage ="شماره باید بین 12 و 15 عدد باشد")]
    [RegularExpression(@"^09[0-9]{11,14}$", ErrorMessage ="فورمت شماره معتبر نیست")]
    public string number {get => _number; set => _number = value?.Trim() ?? string.Empty;}
    [RegularExpression(@"^(regular|agent|investor)$", ErrorMessage ="نوع کاربر نامعتبر است")]
    public string user_type {get; set;} = string.Empty;
    [MinLength(40, ErrorMessage ="ادرس باید بیشتر از 40 کاراکتر باشد")]
    [MaxLength(1000, ErrorMessage ="ادرس نمی تواند بیشتر از 1000 کاراکتر باشد")]
    public string address {get => _address; set => _address = value?.Trim() ?? string.Empty;}

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(fullname) && string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(number) && string.IsNullOrWhiteSpace(user_type) && string.IsNullOrWhiteSpace(address))
        {
            yield return new ValidationResult(
            
                "برای ادیت حداقل یک فیلد وارد کنید",
                new[] {nameof(fullname), nameof(email), nameof(number), nameof(user_type), nameof(address)}
            );
        }
    }






}











