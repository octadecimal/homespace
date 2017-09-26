using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Api
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        ITaskRepository Tasks { get; }
        IItemRepository Items { get; }
        IMineRepository Mines { get; }

        int Complete();
        Task<int> CompleteAsync();
    }
}
