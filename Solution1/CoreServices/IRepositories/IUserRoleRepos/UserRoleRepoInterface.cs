using CoreServices.Entities.UserRoleEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreServices.IRepositories.IUserRoleRepos
{
    public interface UserRoleRepoInterface
    {
        Task AddUserRole(UserRoleModels userRoleModels);
    }
}
