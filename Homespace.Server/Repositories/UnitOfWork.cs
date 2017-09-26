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
        // Database context
        private readonly HomespaceDbContext context;

        // Repositories
        private IUserRepository users;
        private ITaskRepository tasks;
        private IItemRepository items;
        private IMineRepository mines;


        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="context"></param>
        public UnitOfWork(HomespaceDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Users repository.
        /// </summary>
        public IUserRepository Users
        {
            get
            {
                if (users == null) users = new UserRepository(context);
                return users;
            }
        }

        /// <summary>
        /// Tasks repository.
        /// </summary>
        public ITaskRepository Tasks
        {
            get
            {
                if (tasks == null) tasks = new TaskRepository(context);
                return tasks;
            }
        }

        /// <summary>
        /// Tasks repository.
        /// </summary>
        public IItemRepository Items
        {
            get
            {
                if (items == null) items = new ItemRepository(context);
                return items;
            }
        }

        /// <summary>
        /// Mines repository.
        /// </summary>
        public IMineRepository Mines
        {
            get
            {
                if (mines == null) mines = new MineRepository(context);
                return mines;
            }
        }

        /// <summary>
        /// Complete routine.
        /// </summary>
        /// <returns></returns>
        public int Complete()
        {
            return context.SaveChanges();
        }

        /// <summary>
        /// Complete routine (async).
        /// </summary>
        /// <returns></returns>
        public async Task<int> CompleteAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
