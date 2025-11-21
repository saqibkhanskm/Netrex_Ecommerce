using CoreServices.Entities.UserCredsEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreServices.IRepositories.IUserCredsRepos
{
    public interface UserCredsRepoInterface
    {
        Task AddUserCreds(UserCredsModels userCredsModels);
    }
}
