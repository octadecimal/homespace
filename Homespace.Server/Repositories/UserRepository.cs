using Homespace.Server.Api;
using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Repositories
{
    public class UserRepository : Repository<DbUser>, IUserRepository
    {
        public UserRepository(HomespaceDbContext context) : base(context)
        {
            
        }
    }
}
