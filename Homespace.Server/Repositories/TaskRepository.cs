using Homespace.Server.Api;
using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Repositories
{
    public class TaskRepository : Repository<DbTask>, ITaskRepository
    {
        public TaskRepository(HomespaceDbContext context) : base(context)
        {

        }

        public DbTask GetTask(long user, byte slot, byte taskType)
        {
            return SingleOfDefault(t =>
                t.User == user
                && t.Type == taskType
                && t.Slot == slot
            );
        }

        public async Task<DbTask> GetTaskAsync(long user, byte slot, byte taskType)
        {
            return await SingleOfDefaultAsync(t =>
                t.User == user
                && t.Type == taskType
                && t.Slot == slot
            );
        }

        public bool TaskSlotIsEmpty(DbUser user, byte slot, byte taskType)
        {
            return !entities.Any(t =>
                t.User == user.Id
                && t.Type == taskType
                && t.Slot == slot
            );
        }
    }
}
