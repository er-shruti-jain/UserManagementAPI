using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("[Controller]")]
public class UserController : ControllerBase
{
    Dictionary<int, User> _users;
    TokenService tokenService;
    public UserController(Dictionary<int, User> users, TokenService _tokenservice)
    {
        _users = users;
        tokenService = _tokenservice;
    }

    [HttpGet]
    public ActionResult AllUsers()
    {
        return Ok(_users.Values);
    }

    [HttpGet("{id}")]
    public ActionResult GetUserById(int id)
    {
        /*   if (!_users.ContainsKey(id))
              return NotFound($"A user with id : {id} not found");
            
             var user = _users[id]; */

        if (!_users.TryGetValue(id, out var user))
            return NotFound($"A user with id : {id} not found");

        return Ok(user);

    }

    [HttpPost]
    public ActionResult AddUser(User user)
    {
        var id = _users.Keys.DefaultIfEmpty(0).Max() + 1;
        if (!UtilityService.IsValidInput(user.Name, " '-"))
            return BadRequest("Invalid Name");
        if (!UtilityService.IsValidEmail(user.Email))
            return BadRequest("Invalid Email");

        _users.Add(id, user);
        return Ok("User Added Succesfully. Total user: " + _users.Count);
    }

    [HttpDelete]
    public ActionResult DeleteUser(int id)
    {
        if (!_users.ContainsKey(id))
            return NotFound($"A user with id : {id} not found");

        _users.Remove(id);
        return Ok("User Deleted Successfully");
    }

    [HttpPut("{id}")]
    public ActionResult UpdateUser(int id, User user)
    {
        if (!_users.ContainsKey(id))
            return NotFound($"A user with id : {id} not found");

        if (!UtilityService.IsValidInput(user.Name, " '-"))
            return BadRequest("Invalid Name");

        if (!UtilityService.IsValidEmail(user.Email))
            return BadRequest("Invalid Email");

        _users[id] = user;
        return Ok("updated Successfully.");
    }

    [HttpGet("throwexception")]
    public ActionResult throwexception()
    {
        throw new Exception("This is a test exception");

    }

    [Authorize]
    [HttpGet("MyAccount")]
    public ActionResult MyAccount()
    {
        var email =HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;;
        return Ok(new { message = $"Welcome {email}" });
    }

    [HttpGet("gettoken")]
    public ActionResult getToken(string email)
    {
        var token = tokenService.generateToken(email);
        return Ok(new { AccessToken = token });
    }

[HttpGet("request-count")]
public IActionResult GetRequestCount()
{
    return Ok(RequestCountMiddleware.RequestCount);
}

}