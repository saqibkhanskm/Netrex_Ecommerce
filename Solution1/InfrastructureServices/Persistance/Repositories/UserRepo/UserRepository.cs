using CoreServices.Entities.UserEntities;
using CoreServices.IRepositories.IUserRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureServices.Persistance.Repositories.UserRepo
{
    public class UserRepository : UserRepositorieInterface
    {
        public Task UserRegistration(User_Models user_Models)
        {
            throw new NotImplementedException();
        }
    }
}
