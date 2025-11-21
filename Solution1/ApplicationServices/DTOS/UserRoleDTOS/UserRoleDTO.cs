using CoreServices.Enums.RolesEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServices.DTOS.UserRoleDTOS
{
    public class UserRoleDTO
    {
        public Guid UserRole_Id { get; set; }
        public UserRoleEnum Role_Name { get; set; }
        public Guid UserId { get; set; }
    }
}
