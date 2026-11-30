using MangoFusion_API.Models;
using MangoFusion_API.Models.DTO;
using MangoFusion_API.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;
using System.Security.Claims;

namespace MangoFusion_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApiResponse _response;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly string secretKey;

        public AuthController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration
            )
        {
            secretKey = configuration.GetValue<string>("ApiSettings:Secret") ?? "" ;
            _response = new ApiResponse();
            _userManager = userManager;
            _roleManager = roleManager;

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO model)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser newUser = new()
                {
                    Email = model.Email,
                    UserName = model.Email,
                    Name = model.Name,
                    NormalizedEmail = model.Email.ToUpper(),
                };

                var result = await _userManager.CreateAsync(newUser, model.Password);
                if (result.Succeeded)
                {
                    if (!_roleManager.RoleExistsAsync(StaticData.Role_Admin).GetAwaiter().GetResult())
                    {
                        await _roleManager.CreateAsync(new IdentityRole(StaticData.Role_Admin));
                        await _roleManager.CreateAsync(new IdentityRole(StaticData.Role_Customer));
                    }

                    if (model.Role.Equals(StaticData.Role_Admin, StringComparison.InvariantCultureIgnoreCase))
                    {
                        await _userManager.AddToRoleAsync(newUser, StaticData.Role_Admin);
                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(newUser, StaticData.Role_Customer);
                    }


                    _response.StatusCode = HttpStatusCode.OK;
                    return Ok(_response);
                }
                else
                {
                    foreach(var error in result.Errors)
                    {
                        _response.ErrorMessages.Add(error.Description);
                    }
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    return BadRequest(_response);
                }
            }
            else
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                foreach (var error in ModelState.Values)
                {
                    foreach (var item in error.Errors)
                    {
                        _response.ErrorMessages.Add(item.ErrorMessage);
                    }
                }
                return BadRequest(_response);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO model)
        {

    


            if (ModelState.IsValid)
            {
                var userFromDB = await _userManager.FindByEmailAsync(model.Email);

                if (userFromDB != null)
                {

                    bool isValid = await _userManager.CheckPasswordAsync(userFromDB, model.Password);

                    if (!isValid)
                    {
                        _response.IsSuccess = false;
                        _response.Result = new LoginResponseDTO();
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages.Add("Invalid credentials");
                        return BadRequest(_response);
                    }
                    else
                    {
                        JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                        byte[] key = Encoding.ASCII.GetBytes(secretKey);

                        SecurityTokenDescriptor tokenDescriptor = new()
                        {
                            Subject = new ClaimsIdentity([
                                new ("fullname", userFromDB.Name),
                                new("id", userFromDB.Id),
                                new(ClaimTypes.Email, userFromDB.Email!.ToString()),
                                new(ClaimTypes.Role, _userManager.GetRolesAsync(userFromDB).Result.FirstOrDefault()!)
                                ]),
                            Expires = DateTime.UtcNow.AddDays(7),
                            SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                        };
                        SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
                        LoginResponseDTO loginResponse = new()
                        {
                            Email = userFromDB.Email,
                            Token = tokenHandler.WriteToken(token),
                            Role = _userManager.GetRolesAsync(userFromDB).Result.FirstOrDefault()!,
                        };

                        _response.Result = loginResponse;
                        _response.StatusCode = HttpStatusCode.OK;
                        _response.IsSuccess = true;
                        return Ok(_response);
                    }

                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Result = new LoginResponseDTO();
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages.Add("Invalid credentials");
                    return BadRequest(_response);
                }
            }
            else
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                foreach (var error in ModelState.Values)
                {
                    foreach (var item in error.Errors)
                    {
                        _response.ErrorMessages.Add(item.ErrorMessage);
                    }
                }
                return BadRequest(_response);
            }
        }
    }


  
    
}
