using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Api
{
    interface IUnitOfWork
    {
        IUserRepository Users { get; }
        int Complete();
        Task<int> CompleteAsync();
    }
}
