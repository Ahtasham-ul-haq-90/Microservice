using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.DTO.AUTH;
using Application.DTO.ServiceResponse;
using Application.Interface;
using infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace infrastructure.Service
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IConfiguration _config;
        public AuthService(UserManager<AppUser> userManager, IConfiguration config, RoleManager<AppRole> roleManager)
        {
            _userManager = userManager;
            _config = config;
            _roleManager = roleManager;
        }

        public async Task<bool> AssignRoleToUser(AssignRoleToUserDTO model)
        {
            var user = await _userManager.FindByIdAsync(model.UserID.ToString());
            
            if (user == null)
            {
                throw new Exception("User not found");
            }
            else {
                var result = await _userManager.AddToRolesAsync(user, model.Roles);
               return result.Succeeded;
            }

        }

        public async Task<bool> CreateRole(CreateRoleDTO model)
        {
            if (await _roleManager.RoleExistsAsync(model.RoleName)) {
                return false;
            }
            AppRole appRole = new AppRole { 
            Name = model.RoleName,
            NormalizedName = model.RoleName.ToUpper(),
            
            };
            var result = await _roleManager.CreateAsync(appRole);
            return result.Succeeded;
        }

        public Task<bool> DeleteRole(DeleteRoleDTO model)
        {
            throw new NotImplementedException();
        }

        public Task<RoleDTO> GetRole(string roleId)
        {
            throw new NotImplementedException();
        }

        public Task<RoleDTO> GetRoleById(string roleId)
        {
            throw new NotImplementedException();
        }

        public Task<RoleDTO> GetRoleByName(string roleName)
        {
            throw new NotImplementedException();
        }

        public async Task<string> LoginAsync(LoginDto model)
        {
           var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && await _userManager.CheckPasswordAsync(user,model.Password)) {
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub,user.Email),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                };
                var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["jwt:Key"]));
                var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                     issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: model.RememberMe ? DateTime.Now.AddDays(2) : DateTime.Now.AddMinutes(5),
                signingCredentials: creds
                    );
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            throw new Exception("Invalid login attempt");
        }

        public async Task<UserRegisterDTO> RegisterAsync(RegisterDTO model)
        {
            var User = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
            };
            var result = await _userManager.CreateAsync(User,model.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", " ,result.Errors.Select(x=>x.Description)));
            }
            AssignRoleToUserDTO assignRoleToUserDTO = new AssignRoleToUserDTO { 
            UserID = User.Id,
            Roles = model.
            }
            await AssignRoleToUser(User.Id,)
            return new UserRegisterDTO { 
            Id = User.Id,
            Name = model.UserName,
            };
        }

        public Task<bool> UpdateRole(UpdateRoleDTO model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateRole(AssignRoleToUserDTO model)
        {
            throw new NotImplementedException();
        }
    }
}
