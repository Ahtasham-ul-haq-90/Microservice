using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.AUTH
{
    public record RoleDTO
    {
        public string RoleName { get; set; }
        public Guid RoleId { get; set; }
    }
    public record CreateRoleDTO {
    public string RoleName { get; set; }
    }
    public record UpdateRoleDTO { 
    public Guid RoleId { get; set; }
    public string RoleName { get; set; }
    }
    public record DeleteRoleDTO {
    public Guid RoleID { get; set; }
    }
    public record AssignRoleToUserDTO {
        public Guid UserID { get; set; }
    public List<string> Roles { get; set; }
    }
    
}
