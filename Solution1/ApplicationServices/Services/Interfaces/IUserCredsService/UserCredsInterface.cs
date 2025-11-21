using ApplicationServices.DTOS.UserCredsDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServices.Services.Interfaces.IUserCredsService
{
    public interface UserCredsInterface
    {
        Task AddUserCreds(UserCredsDTO userCredsDTO);
    }
}
