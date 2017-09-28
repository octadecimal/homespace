using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Homespace.Shared.Requests;
using Homespace.Shared.Results;
using Homespace.Server.Models;
using Homespace.Shared.Constants;
using Homespace.Server.Api;
using Homespace.Server.Repositories;
using Homespace.Server.Factories;

namespace Homespace.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/Explore")]
    public class ExploreController : HomespaceController
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="context"></param>
        public ExploreController(HomespaceDbContext context) : base(context)
        {
            
        }

        // POST: api/Explore
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]ExploreRequest request)
        {
            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(context); 
            ExplorationResult result = new ExplorationResult();

            // Validate
            bool validRequest = await Validate(request, unitOfWork, result);
            if(!validRequest)
            {
                return Ok(result);
            }

            // Get task
            DbTask task = await unitOfWork.Tasks.GetTaskAsync(user.Id, request.Slot, TaskTypes.Exploration);

            // Handle action
            if(request.Action == "start")
            {
                // Check if task does not already exist at slot
                if(task != null)
                {
                    result.Error = Errors.SlotNotEmpty;
                    return Ok(result);
                }

                // Create db task
                task = new DbTask();
                task.User = request.User;
                task.Type = TaskTypes.Exploration;
                task.Slot = request.Slot;
                task.Start = DateTime.Now.Ticks;
                task.Finish = DateTime.Now.AddSeconds(6000).Ticks;

                // Add to repository
                await unitOfWork.Tasks.AddAsync(task);

                // Attach task to result
                result.Task = task;
            }
            else if(request.Action == "finish")
            {
                // Check that task exists
                if(task == null)
                {
                    result.Error = Errors.SlotIsEmpty;
                    return Ok(result);
                }

                // Check if task is ready to be completed
                if(task.Finish <= DateTime.Now.Ticks)
                {
                    // Remove task
                    unitOfWork.Tasks.Remove(task);

                    // Create exploration factory
                    ExplorationFactory factory = new ExplorationFactory(user);
                    DbMine mine = factory.Create();

                    // Save mine
                    await unitOfWork.Mines.AddAsync(mine);
                }
                else
                {
                    result.Error = Errors.TaskNotFinished;
                    return Ok(result);
                }
            }
            else
            {
                result.Error = Errors.InvalidAction;
                return Ok(result);
            }

            // Complete
            await unitOfWork.CompleteAsync();
            return Ok(result);
        }
    }
}
