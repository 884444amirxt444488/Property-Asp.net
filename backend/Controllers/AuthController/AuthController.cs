

using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


[Controller]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly Auth auth;
    private readonly ILogger<AuthController> _logger;

    public AuthController(Auth auth, ILogger<AuthController> logger)
    {
        this.auth = auth;
        this._logger = logger;
    }



    [HttpPost("SendVerificationCodeToUser")]
    public async Task<ActionResult> SendVerificationCodeToUser([FromBody] EmailVeifyDto emailVeifyDto)
    {
        try
        {
            await auth.SendVerificationCodeToUser(emailVeifyDto);
            return Ok(new
            {
                Message = "کد به ایمیل ارسال شد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from SendVerificationCodeToUser");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("VerifyCode")]
    public async Task<ActionResult> VerifyCode([FromBody] VerifyCode verifyCode)
    {
        try
        {
            await auth.VerifyCode(verifyCode);
            return Ok(new
            {
                Message = "کد تایید شد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from VerifyCode");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("R/Signup")]
    public async Task<ActionResult> Signup([FromBody] SignupDto signupDto)
    {
        try
        {
            SignupReturning signupReturning = await auth.Signup(signupDto);
            Response.Cookies.Append("RefreshToken", signupReturning.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(14),
                Path = "R/api/Auth/"
            });
            return Ok(new
            {
                Message = "ثبت نام انجام شد",
                AccessToken = signupReturning.AccessToken
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Signuo");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("R/Login")]
    public async Task<ActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            LoginReturningDto loginReturningDto = await auth.Login(loginDto);
            Response.Cookies.Append("RefreshToken", loginReturningDto.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(14),
                Path = "R/api/Auth/"
            });
            return Ok(new
            {
                Message = "شما به سایت دخول کردید",
                AccessToken = loginReturningDto.AccessToken
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Login");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [Authorize]
    [HttpGet("Profile")]
    public async Task<ActionResult> Profile()
    {
        if (!long.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out long UserId))
        {
            return StatusCode(401, "ابتدا دخول کنید");
        }
        try
        {
            ProfileReturningDto profileReturningDto = await auth.Profile(UserId);
            return Ok(new
            {
                Message = "خوش امدید",
                fullname = profileReturningDto.fullname,
                Email = profileReturningDto.Email,
                Number = profileReturningDto.Number,
                User_type = profileReturningDto.User_type,
                Address = profileReturningDto.Address,
                last_login = profileReturningDto.last_login
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Profile");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [Authorize]
    [HttpDelete("Delete")]
    public async Task<ActionResult> DeleteUser()
    {
        if (!long.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out long UserId))
        {
            return StatusCode(401, "ابتدا دخول کنید");
        }
        try
        {
            await auth.DeleteUser(UserId);
            return Ok(new
            {
                Message = "اکانت شما حذف شد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Delete user");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [Authorize]
    [HttpPatch("Edit")]
    public async Task<ActionResult> EditUser([FromBody] EditUserDto editUserDto)
    {
        if (!long.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out long UserId))
        {
            return StatusCode(401, "ابتدا دخول کنید");
        }
        try
        {
            await auth.EditUser(UserId, editUserDto);
            return Ok(new
            {
                Message = "اکانت شما بروز شد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Edit user");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [Authorize]
    [HttpPost("R/EditPassword")]
    public async Task<ActionResult> EditPassword([FromBody] EditPasswordDto editPasswordDto)
    {
        if (!long.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out long UserId))
        {
            return StatusCode(401, "ابتدا دخول کنید");
        }
        try
        {
            string RefreshToken = Request.Cookies["RefreshToken"] ?? "";
            string RefreshTokenN = await auth.EditPassword(UserId, editPasswordDto, RefreshToken);
            Response.Cookies.Append("RefreshToken", RefreshTokenN, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(14),
                Path = "R/api/Auth/"
            });
            return Ok(new
            {
                Message = "رمز شما تغییر کرد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Edit password");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("Get/Change/Password/Code")]
    public async Task<ActionResult> GetChangePasswordCode([FromBody] ChangePasswordDto changePasswordDto)
    {
        try
        {
            await auth.SendCodeToForgottenPassword(changePasswordDto);
            return Ok(new
            {
                Message = "کد به شما ارسال شد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Get/Change/Password/Code");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("Change/Forgotten/Password")]
    public async Task<ActionResult> CheckCodeToChangePassword([FromBody] CheckVerifyCode checkVerifyCode)
    {
        try
        {
            await auth.CheckCodeToChangePassword(checkVerifyCode);
            return Ok(new
            {
                Message = "رمز شما تغییر کرد"
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from Change/Forgotten/Password");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    [HttpPost("R/Get/AccessToken")]
    public async Task<ActionResult> RefreshToken()
    {
        try
        {
            string RefreshToken = Request.Cookies["RefreshToken"] ?? "";
            RefreshTokenReturningDto NewRefreshToken = await auth.RefreshToken(RefreshToken);
            Response.Cookies.Append("RefreshToken", NewRefreshToken.NewRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(14),
                Path = "/api/Auth/R"
            });
            return Ok(new
            {
                AccessToken = NewRefreshToken.AccessToken
            });
        }
        catch (AppError Error)
        {   
            return StatusCode(Error.StatusCode, Error.Message);
        }
        catch (Exception Error)
        {
            _logger.LogError(Error, "Error from R/Get/AccessToken");
            return StatusCode(500, "مشکلی پیش امد. بعدا دوباره امتحان کنید");
        }
    }
    




}











