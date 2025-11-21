using ApplicationServices.DTOS.UserDTOS.AccountDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationServices.Services.Interfaces.IUserServices
{
    public interface UserServicesInterface
    {
        Task RegisterUser(UserRegistrationDTOS userRegistrationDTOS);
    }
}
