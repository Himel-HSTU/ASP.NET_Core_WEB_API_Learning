using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace TodoApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IConfiguration _config; 
    public AuthenticationController(IConfiguration config)
    {
        _config = config;
    }
    public record AuthenticationData(string? UserName, string? Password);
    public record UserData(int Id, string FirstName, string LastName, string UserName);

    [HttpPost("token")]
    [AllowAnonymous]
    public ActionResult<string> Authenticate([FromBody] AuthenticationData data)
    {
        var user = ValidateCredentials(data);
        if (user is null)   
        {
            return Unauthorized(); 
        }
        string token = GenerateToken(user);
        return Ok(token);
    }

    private string GenerateToken(UserData user)
    {
        var secretKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config.GetValue<string>("Authentication:SecretKey"))); // This is like stamp of our application, we will use this to sign our new token and verify it later.

        var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256); // secretKey → Which key should sign the token? HmacSha256 → Which signing algorithm should be used?

        List<Claim> claims = new ();

        claims.Add(new(JwtRegisteredClaimNames.Sub, user.Id.ToString()));
        claims.Add(new(JwtRegisteredClaimNames.UniqueName, user.UserName));
        claims.Add(new(JwtRegisteredClaimNames.GivenName, user.FirstName));
        claims.Add(new(JwtRegisteredClaimNames.FamilyName, user.LastName));
        //Claims are like some information about the user that we want to include in the token.We can use those information later to identify the user and authorize them .

        var token = new JwtSecurityToken(
            _config.GetValue<string>("Authentication:Issuer"),
            _config.GetValue<string>("Authentication:Audience"),
            claims,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMinutes(1),
            signingCredentials);
        // Creating a new object of JwtSecurityToken class and passing the required parameters to it. The parameters are Issuer, Audience, Claims, NotBefore, Expires and SigningCredentials
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private UserData? ValidateCredentials(AuthenticationData data)
    {
        // Here we will do just a forced Validation,Not production standard at all..Have to replace this with actual call to our Auth System
        if ((CompareValues(data.UserName,"himel")) && (CompareValues(data.Password,"himel1234")))   
        {
            return new UserData(1, "Himel", "Rahman", data.UserName!);
        }
        if ((CompareValues(data.UserName, "admin")) && (CompareValues(data.Password, "admin1234")))
        {
            return new UserData(2, "Admin", "Panel", data.UserName!);
        }
        return null;
    }

    private bool CompareValues(string? actual,string? expected)
    {
        if (actual is not null)
        {
            if (actual.Equals(expected))
            {
                return true;
            }
        }
        return false;
    }
}



// Whenever we need to access the configuration settings, we can use this variable to access the configuration settings. like appsettings.json file or secrets.json file.It is private because we don't want to expose it to the outside world. It is readonly because we don't want to change it after it is initialized.

// Record types are a new feature in C# 9.0 that allows us to create immutable data types with value-based equality. They are useful for creating data transfer objects (DTOs) that are used to transfer data between different layers of an application. In this case, we are using a record type to represent the authentication data that is sent from the client to the server. The record type has two properties: Username and Password. The properties are nullable because we want to allow the client to send null values for these properties.


/*
 * ==========================================
 * JWT AUTHENTICATION - TOKEN GENERATION
 * ==========================================
 *
 * FLOW:
 * 1. Client sends Username + Password.
 * 2. ValidateCredentials() checks the credentials.
 * 3. If invalid -> Return Unauthorized (401).
 * 4. If valid -> Generate a JWT token.
 * 5. Client receives the token and sends it with future API requests.
 *
 *
 * RECORDS:
 * - Record is a C# data type mainly used to hold data.
 * - Less boilerplate than writing a regular class manually.
 * - Record can be used as a DTO (Data Transfer Object).
 *
 * AuthenticationData -> Receives login credentials from the client.
 * UserData            -> Holds the validated user's information.
 *
 *
 * GENERATE TOKEN:
 *
 * 1. SECRET KEY
 *    - Read SecretKey from configuration (User Secrets).
 *    - Convert string into bytes.
 *    - Create a SymmetricSecurityKey.
 *    - Used to digitally sign the JWT.
 *
 * 2. SIGNING CREDENTIALS
 *    - Specify the secret key and signing algorithm.
 *    - HmacSha256 is the algorithm used to sign the token.
 *    - Helps detect whether the token has been modified.
 *
 * 3. CLAIMS
 *    - Claims are pieces of information about the authenticated user.
 *    - Stored inside the JWT payload.
 *    - Can contain UserId, Username, FirstName, Role, Permissions, etc.
 *
 *    Common JWT claims:
 *    sub          -> Subject / User ID
 *    unique_name  -> Username
 *    given_name   -> First name
 *    family_name  -> Last name
 *
 *    Custom claims can also be added as required.
 *    NEVER store passwords or secret keys in claims.
 *
 * 4. JWT OBJECT
 *    Combine:
 *    - Issuer     -> Who created the token?
 *    - Audience   -> Who is the token intended for?
 *    - Claims     -> What information does it contain?
 *    - NotBefore  -> When does it become valid?
 *    - Expires    -> When does it expire?
 *    - Credentials-> How is it signed?
 *
 *    DateTime.UtcNow is used to avoid timezone inconsistencies.
 *
 * 5. WRITE TOKEN
 *    - JwtSecurityTokenHandler().WriteToken()
 *    - Converts the JWT object into an actual token string.
 *    - This string is returned to the client.
 *
 *
 * REMEMBER:
 * Authentication = Who are you?
 * Authorization  = What are you allowed to do?
 *
 * JWT authentication validates the token on subsequent requests.
 * Claims can then be used for authorization decisions.
 *
 * NOTE:
 * This project uses hardcoded credentials for learning purposes.
 * Real applications must validate users against a database/identity
 * system and use secure password hashing.
 *
 * ==========================================
 */