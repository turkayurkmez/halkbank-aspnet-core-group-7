using System;
using System.Text;
using ECommerce.Application.Features.Auth.Login;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Application.Auth;

public interface IJwtService
{
    AuthResponse CreateToken(AppUser user);
}


public class JwtService : IJwtService
{
    public const string Issuer = "api.ecommerce";
    public const string Audience = "client.ecommerce";
    public const string SigningKey = "bu-deger-elbette-burada-olmamali-bir-sir-gibi-saklanmali-belki-env-dosyasinda";
    public const int TokenExpireMinutes =15;

    public AuthResponse CreateToken(AppUser user)
    {
        var expires = DateTime.Now.AddMinutes(TokenExpireMinutes);


        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        
        var descriptor = new SecurityTokenDescriptor
        {
             Issuer = Issuer,
             Audience = Audience,
             IssuedAt = DateTime.Now,
             NotBefore = DateTime.Now,
             Expires = expires,
             SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256),
             Claims = new Dictionary<string, object>
             {
                 [JwtRegisteredClaimNames.Sub] = user.Id,
                 [JwtRegisteredClaimNames.Email] = user.Email,
                 ["name"] = user.FullName,
                 ["birthdate"] = user.BirthDate.ToString("yyyy-MM-dd"),
                 ["role"] = user.Roles
             }
        };


        return new AuthResponse(handler.CreateToken(descriptor), expires);
    }
}

