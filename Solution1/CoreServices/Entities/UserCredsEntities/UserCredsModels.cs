using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreServices.Entities.UserCredsEntities
{
    public class UserCredsModels
    {
        [Key]
        public Guid Cred_Id {  get; set; }
        public Guid User_Id { get; set; }
        public byte[] PasswordHash { get; set; } = [];
        public byte[] PasswordSalt { get; set; }= [];
        public string OTP { get; set; } = string.Empty;
    }
}
