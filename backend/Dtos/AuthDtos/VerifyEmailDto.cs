


using System.ComponentModel.DataAnnotations;

public class EmailVeifyDto
{
    private string _email = string.Empty;


    [Required(ErrorMessage ="ایمیل ضروری است")]
    [MinLength(4, ErrorMessage ="ایمیل نمی تواند کمتر از 4 کاراکتر باشد")]
    [MaxLength(200, ErrorMessage ="ایمیل نمی تواند بیشتر از 200 کاراکتر باشد")]
    [EmailAddress(ErrorMessage ="فورمت ایمیل نامعتبر است")]
    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com${4,200}", ErrorMessage ="فورمت ایمیل نامعتبر است")]
    public string Email {get => _email; set => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;}

    



}







