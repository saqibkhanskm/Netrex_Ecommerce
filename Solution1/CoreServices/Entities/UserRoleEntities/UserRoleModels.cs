using CoreServices.Enums.RolesEnums;
using System.ComponentModel.DataAnnotations;

namespace CoreServices.Entities.UserRoleEntities
{
    public class UserRoleModels
    {
        [Key]
        public Guid UserRole_Id {  get; set; }
        public  UserRoleEnum Role_Name { get; set; }
        public Guid UserId { get; set; }
    }
}
