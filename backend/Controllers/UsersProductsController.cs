
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shop_project_cs.Dtos.UsersProductsDtos;

[ApiController]
[Route("api/[controller]")]

public class UsersProductsController : ControllerBase
{
    private readonly Users_Products UP;

    public UsersProductsController(Users_Products UP)
    {
        this.UP = UP;
    }    

    [Authorize]
    [EnableRateLimiting("LoginLimiter")]
    [HttpPost("AddAd")]
    public async Task<IActionResult> AddAd([FromForm] AddUserProductDto UPD)
    {
        if (!int.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out int UserId))
        {
            return Unauthorized("Not login. login first");
        }
        try
        {
            UsersProductsOutPutsDto Result = await  UP.Add_User_Product(UserId, UPD);
            
            return Ok(new
            {
                Price = Result.Price,
                Property_type = Result.Property_type,
                Description = Result.Description,
                Address = Result.Address,
                Photo_address = Result.Photo_address
            });
        }
        catch (AppErr ApE)
        {
            return StatusCode(ApE.StatusCode, ApE.Message);
        }
        catch (Exception Err)
        {
            Console.WriteLine($"Error to add ad: {Err}");
            return StatusCode(500, "Error from server. please try later");
        }
    }
    [Authorize]
    [EnableRateLimiting("LoginLimiter")]
    [HttpPost("DeleteUserProduct")]
    public async Task<IActionResult> DeleteUserProduct([FromQuery] int Id)
    {
        try
        {
            bool Result = await  UP.Delete_User_product(Id);
            
            return Ok(new
            {
                Message = "Product deleted successfully"
            });
        }
        catch (AppErr ApE)
        {
            return StatusCode(ApE.StatusCode, ApE.Message);
        }
        catch (Exception Err)
        {
            Console.WriteLine($"Error to delete ad: {Err}");
            return StatusCode(500, "Error from server. please try later");
        }
    }
}







