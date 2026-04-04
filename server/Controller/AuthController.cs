using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Dto.Auth;
using server.Extension;
using server.Interface;
using server.Models;
using server.Service;

namespace server.Controller;
[ApiController]
[Route("/api/[controller]")]
public class AuthController:ControllerBase
{
     private readonly ApplicationDbContext _context;
     private readonly UserManager<User> _userManager;
     private readonly SignInManager<User> _signInManager;
     private readonly ITokenService _tokenService;
     private readonly IConfiguration _configuration;


     public AuthController(
          ApplicationDbContext context,
          UserManager<User> userManager,
          SignInManager<User> signInManager,
          ITokenService tokenService,
          IConfiguration configuration)
     {
          _context = context;
          _userManager = userManager;
          _signInManager = signInManager;
          _tokenService = tokenService;
          _configuration = configuration;
     }


     [HttpPost("register")]
     public async Task<IActionResult> Register([FromBody] UserRegisterDto userDto)
     {
          if (await _userManager.FindByEmailAsync(userDto.Email)!=null || 
              await _userManager.FindByNameAsync(userDto.Name)!=null
              )
          {
               return BadRequest(new {message="user already exist"});
          }
          
          var createUser = new User
          {
               UserName = userDto.Name,
               Email = userDto.Email,
               Name = userDto.Name,
          };

          var createrResult = await _userManager.CreateAsync(createUser, userDto.Password);
          if (!createrResult.Succeeded)
          {
               var details = createrResult.Errors
                    .GroupBy(x => x.Code)
                    .ToDictionary(x => x.Key, x => x.Select(y => y.Description).ToArray());

               return BadRequest(new {message = "Registration Failed",errors=details});
          }

          var accessToken = await _tokenService.CreateToken(createUser);
          var refreshToken = await _tokenService.GenerateRefreshTokenAsync(createUser);

          return Ok(new NewUserDto
          {
               accessToken = accessToken,
               refreshToken = refreshToken
          });
     }

     [HttpPost("login")]
     public async Task<IActionResult> Login([FromBody] UserLoginDto userDto)
     {
          var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == userDto.Email);
          if (user==null)
          {
               return Unauthorized();
          }

          var result = await _signInManager.PasswordSignInAsync(
               user,
               userDto.Password,
               isPersistent:false,
               lockoutOnFailure:true
          );

          if (result.IsLockedOut)
          {
               
          }

          if (!result.Succeeded)
          {
               throw new Exception("login failed");
          }

          var accessToken = await _tokenService.CreateToken(user);
          var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user);

          return Ok(
                    new NewUserDto
                    {
                         accessToken = accessToken,
                         refreshToken = refreshToken
                    }
               );
     }

     [HttpPost("refresh")]
     public async Task<IActionResult> Refresh([FromBody] RefreshRequestBody refreshRequestDto)
     {
          if (!string.IsNullOrWhiteSpace(refreshRequestDto.refreshToken))
          {
               throw new Exception("Unauthorized");
          }

          var hash = _tokenService.HashToken(refreshRequestDto.refreshToken);
          var user = await _context.Users.FirstOrDefaultAsync(x => x.RefreshTokenHash == hash);
          if (user==null||user.RefreshTokenExpires==null||user.RefreshTokenExpires < DateTime.UtcNow)
          {
               return Unauthorized("Unauthorized");
          }

          var accessToken = await _tokenService.CreateToken(user);
          var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user);

          return Ok(new NewUserDto
          {
               accessToken = accessToken,
               refreshToken = refreshToken
          });
     }

     [HttpGet("me")]
     public async Task<IActionResult> GetMe()
     {
          var userId = User.GetUserId();
          var me = await _context.Users.Where(x => x.Id == userId).Select(x=> new
          {
               x.UserName,
               x.Email,
               x.Name,
               x.LastName,
               x.Blogs
          }).FirstOrDefaultAsync();

          if (me==null)
          {
               return NotFound("user not found");
          }
          
          return Ok(me);
     }
}