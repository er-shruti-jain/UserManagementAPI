using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class TokenService
{
    string _audience;
    string _issuer;
    string _key;
    int _expiresin;
    public TokenService(IConfiguration _config)
    {
        _audience = _config["JWT:Audience"];
        _issuer= _config["JWT:Issuer"];
        _key= _config["JWT:Key"];
        _expiresin = Convert.ToInt32(_config["JWT:ExpiresIn"]);
    }

    public string generateToken(string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var claims = new[]
        {
          new Claim(JwtRegisteredClaimNames.Sub,email),
          new Claim(ClaimTypes.Role,"User"),
          new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())  
        };

        var tokenDescriptor = new JwtSecurityToken
        (
            audience:_audience,
            issuer:_issuer,
            expires:DateTime.Now.AddMinutes(_expiresin),
            claims:claims,
            signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256)            

        );

        var tokenhandler = new JwtSecurityTokenHandler();
        
        return tokenhandler.WriteToken(tokenDescriptor);;
    }
}