using ApplicationServices.DTOS.UserDTOS.AccountDTOS;
using ApplicationServices.Services.Interfaces.IUserServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServices.Services.Implementations.UserImplementation
{
    public class UserService : UserServicesInterface

    {
        public Task RegisterUser(UserRegistrationDTOS userRegistrationDTOS)
        {
            throw new NotImplementedException();
        }
    }
}
