using Homespace.Server.Api;
using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HomespaceDbContext context;

        private IUserRepository users;

        public UnitOfWork(HomespaceDbContext context)
        {
            this.context = context;
        }

        public IUserRepository Users
        {
            get
            {
                if(users == null)
                {
                    users = new UserRepository(context);
                }

                return users;
            }

            private set
            {
                users = value;
            }
        }

        public int Complete()
        {
            return context.SaveChanges();
        }

        public async Task<int> CompleteAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
