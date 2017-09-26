using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Api
{
    public interface ITaskRepository : IRepository<DbTask>
    {
        DbTask GetTask(long user, byte taskType, byte slot);
        Task<DbTask> GetTaskAsync(long user, byte taskType, byte slot);
        //bool TaskSlotIsEmpty(DbUser user, byte taskType, byte slot);
    }
}
