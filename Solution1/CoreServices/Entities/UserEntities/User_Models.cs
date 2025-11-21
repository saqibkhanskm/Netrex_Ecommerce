using CoreServices.Enums.UserStatusEnums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreServices.Entities.UserEntities
{
    public class User_Models
    {
        [Key]
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; }= string.Empty;
        public string ImageUrl {  get; set; }=string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public UserStatusEnum UserStatus { get; set; }
        public DateOnly CreatedAt {  get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
