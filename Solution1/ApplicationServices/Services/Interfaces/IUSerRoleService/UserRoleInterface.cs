using ApplicationServices.DTOS.UserRoleDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServices.Services.Interfaces.IUSerRoleService
{
    public interface UserRoleInterface
    {
        Task AddUserRoles(UserRoleDTO userRoleDTO);
    }
}
