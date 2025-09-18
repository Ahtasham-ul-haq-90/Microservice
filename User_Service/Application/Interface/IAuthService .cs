using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTO.AUTH;
using Application.DTO.ServiceResponse;

namespace Application.Interface
{
    public interface IAuthService
    {
        Task<UserRegisterDTO> RegisterAsync(RegisterDTO model);
        Task<string> LoginAsync(LoginDto model);
        public Task<bool> CreateRole(CreateRoleDTO model);
        public Task<bool> UpdateRole(UpdateRoleDTO model);
        public Task<bool> DeleteRole(DeleteRoleDTO model);
        public Task<RoleDTO> GetRole(string roleId);
        public Task<RoleDTO> GetRoleByName(string roleName);
        public Task<RoleDTO> GetRoleById(string roleId);
        public Task<bool> AssignRoleToUser(AssignRoleToUserDTO model);
        public Task<bool> UpdateRole(AssignRoleToUserDTO model);
    }
}
