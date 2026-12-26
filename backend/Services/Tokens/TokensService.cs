


using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class Tokens
{
    private readonly IConfiguration _tokensconfiuration;

    public Tokens(IConfiguration configuration)
    {
        this._tokensconfiuration = configuration;
    }

    public string CreateAccessToken(long UserId)
    {
        string SecurityKey = _tokensconfiuration["SecurityKey"] ?? throw new InvalidOperationException("SecurityKey not found");
        string Issuer = _tokensconfiuration["Issuer"] ?? throw new InvalidOperationException("Issuer not found");
        string Audince = _tokensconfiuration["Audince"] ?? throw new InvalidOperationException("Audince not found");
        int ExpiresMinutes = _tokensconfiuration.GetValue<int?>("Jwt:ExpiresMinutes") ?? throw new InvalidOperationException("ExpiresMinutes not found");


        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(SecurityKey)
        );


        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, UserId.ToString())
        };

        var creadentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );



        var AccessToken = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audince,
            expires: DateTime.UtcNow.AddMinutes(ExpiresMinutes),
            claims: claims,

            signingCredentials: creadentials
        );


        return new JwtSecurityTokenHandler().WriteToken(AccessToken);
    }


    public string CreateRefreshToken()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToHexString(bytes);
    }

}






