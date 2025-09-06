using AutoMapper;
using BusinessObject.DTO.User;
using BusinessObject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Repositories.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _repository = new UserRepository();
        private readonly IHttpContextAccessor _httpContext;
        private readonly IConfiguration _configuration;

        public UsersController(IMapper mapper, IConfiguration configuration, IHttpContextAccessor httpContext)
        {
            _mapper = mapper;
            _configuration = configuration;
            _httpContext = httpContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _repository.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _repository.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> PostUser(CreateUserRequest request)
        {
            var createUser = _mapper.Map<User>(request);
            await _repository.SaveUserAsync(createUser);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _repository.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            await _repository.DeleteUserAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
        {
            var existingUser = await _repository.GetUserByIdAsync(id);
            if (existingUser == null) return NotFound();

            var updateUser = _mapper.Map<User>(request);
            updateUser.PassWord = existingUser.PassWord;
            await _repository.UpdateUserAsync(updateUser);
            return NoContent();
        }
        [HttpPut("changePassword/{id}")]
        [Authorize]
        public async Task<IActionResult> ChangePasswordUser(int id, ChangePasswordRequest request)
        {
            var existingUser = await _repository.GetUserByIdAsync(id);
            if (existingUser == null) return NotFound();
            if (!request.CurrentPassword.Equals(existingUser.PassWord))
            {
                return BadRequest("Incorrect Password");
            }
            await _repository.ChangePasswordAsync(request);
            return NoContent();
        }


        [HttpPost("signin")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenViewModel>> signin([FromBody] LoginRequest model)
        {
            #region Parameters Validation
            if (model == null)
            {
                model = new LoginRequest();
                TryValidateModel(model);
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            #endregion
            var loginResult = await _repository.Login(model);
            if (loginResult == null)
            {
                return Ok(false);
            }
            var account = loginResult.UserProfile;
            var claims = new List<Claim>();
            claims.Add(new Claim(nameof(account.UserId), account.UserId.ToString()));
            claims.Add(new Claim(nameof(account.UserName), account.UserName));
            claims.Add(new Claim(nameof(account.RoleName), account.RoleName));
            loginResult.Code = GenerateJwtToken(account);
            return Ok(loginResult);
        }
        private string GenerateJwtToken(UserViewModel user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
           new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()), // sub = userId (dùng cho logic chính)
           new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
           new Claim("RoleName", user.RoleName.ToString()), // Optional: redundancy
           new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName), // thêm username
           new Claim(JwtRegisteredClaimNames.Name, user.FullName),
            };
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(Convert.ToDouble(jwtSettings["ExpiryInDays"])),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
