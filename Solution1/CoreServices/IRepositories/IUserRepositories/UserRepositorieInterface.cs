using CoreServices.Entities.UserEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreServices.IRepositories.IUserRepositories
{
    public interface UserRepositorieInterface
    {
        Task UserRegistration(User_Models user_Models);
    }
}
