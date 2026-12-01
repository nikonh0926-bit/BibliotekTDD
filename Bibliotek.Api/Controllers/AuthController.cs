
using Bibliotek.Api.Dto;
using Bibliotek.Api.Data;
using Bibliotek.Api.Services;
using Bibliotek.Api.Security;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace Bibliotek.Api.Controllers;

[ApiController]
[Route("Auth")]

public class AuthController : ControllerBase
{
    private readonly ITokenReader _tokenReader;
    private readonly BibliotekDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenReader tokenReader, BibliotekDbContext context, IConfiguration configuration)
    {
        _tokenReader = tokenReader;
        _context = context;
        _configuration = configuration;
    }
    [HttpPost("Register")]
    public IActionResult Register(RegisterRequest request)
    {
        if(_context.Users.Any(u => u.Username == request.Username))
            return BadRequest("This username already exists");
        
        _context.Add(new User
        {
            Username = request.Username,
            password = HashPasswords.HashAndSaltPassword(request.Password)
        });
        _context.SaveChanges();
        return Ok("User has been registered succesfully");
    }

    [HttpPost("Login")]
    public IActionResult Login(LoginRequest request)
    {

        var user = _context.Users.FirstOrDefault(u => u.Username == request.Username);
        if(user == null || !HashPasswords.VerifyPassword(request.Password, user.password))
            return Unauthorized("Invalid username or password");

        var key = _configuration["Jwt:Key"];

        if(string.IsNullOrEmpty(key))
            throw new InvalidOperationException("Jwt signing key is not configured");

        var token = _tokenReader.CreateToken(user, _configuration["Jwt:Key"]!);
        
        return Ok(new {token});
    }

    [HttpGet("Token")]
    public IActionResult ReadToken()
    {
        var result = _tokenReader.ReadToken(Request.Headers.Authorization.ToString());

        if (result is null)
        {
            return BadRequest("Invalid or unreadable token");
        }
        return Ok(result);
    }
}