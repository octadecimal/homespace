using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Homespace.Server.Requests;
using Homespace.Server.Results;
using Homespace.Server.Models;
using Homespace.Shared.Constants;
using Homespace.Server.Api;
using Homespace.Server.Repositories;

namespace Homespace.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/Explore")]
    public class ExploreController : Controller
    {
        private readonly HomespaceDbContext _context;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="context"></param>
        public ExploreController(HomespaceDbContext context)
        {
            _context = context;
        }

        // GET: api/Explore
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Explore/5
        [HttpGet("{id}", Name = "Get")]
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Explore
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]ExploreRequest request)
        {
            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(_context); 
            ExploreResult result = new ExploreResult();

            // Get user
            DbUser user = await unitOfWork.Users.GetAsync(request.User);

            // Handle non-existant user
            if(user == null)
            {
                result.Error = Errors.USER_NOT_FOUND;
                return Ok(result);
            }

            // Handle action
            if(request.Action == "start")
            {

            }
            else if(request.Action == "finish")
            {

            }

            // Complete
            await unitOfWork.CompleteAsync();
            return Ok(result);
        }

        // POST: api/Explore
        /*[HttpPost]
        public async Task<IActionResult> Post2([FromBody]ExploreRequest request)
        {
            ExploreResult result = new ExploreResult();

            // Ensure user exists
            bool userExists = await _context.DbUser.AnyAsync(u => u.Id == request.User);
            if(!userExists)
            {
                result.Error = Errors.USER_NOT_FOUND;
                return Ok(result);
            }

            if (request.Action == "start")
            {
                // Ensure task at slot does not already exist
                bool slotNotEmpty = await _context.DbExplorationTask.AnyAsync(t => t.User == request.User && t.Slot == request.Slot);
                
                // Handle non-empty slot
                if(slotNotEmpty)
                {
                    result.Error = Errors.SLOT_NOT_EMPTY;
                    return Ok(result);
                }

                // Create db result
                DbExplorationTask task = new DbExplorationTask();
                task.User = request.User;
                task.Start = DateTime.Now.Ticks;
                task.Finish = DateTime.Now.AddSeconds(60).Ticks;
                task.Slot = request.Slot;

                // Save db result
                await _context.DbExplorationTask.AddAsync(task);
                await _context.SaveChangesAsync();

                // Save task on result
                result.Task = task;
            }
            else if(request.Action == "finish")
            {
                // Ensure task at slot has a task
                bool slotNotEmpty = await _context.DbExplorationTask.AnyAsync(t => t.User == request.User && t.Slot == request.Slot);

                // Handle empty slot
                if(!slotNotEmpty)
                {
                    result.Error = Errors.SLOT_IS_EMPTY;
                    return Ok(result);
                }

                // Get task
                DbExplorationTask task;
                try
                {
                    task = await _context.DbExplorationTask.SingleAsync(t => t.User == request.User && t.Slot == request.Slot);
                }
                catch(Exception e)
                {
                    result.Error = Errors.TASK_NOT_FOUND;
                    return Ok(result);
                }

                // Check if task is completed
                if(DateTime.Now.Ticks >= task.Finish)
                {
                    // Remove task
                    _context.DbExplorationTask.Remove(task);

                    // TODO: 
                    // HANDLE TASK FINISH HERE

                    // Save
                    await _context.SaveChangesAsync();
                }
                else
                {
                    result.Error = Errors.TASK_NOT_FINISHED;
                }
            }

            return Ok(result);
        }*/
    }
}
