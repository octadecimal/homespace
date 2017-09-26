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
            System.Diagnostics.Debug.WriteLine("~~~~~~~~~~~ CONTEXT: " + (context != null));

            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(context); 
            ExplorationResult result = new ExplorationResult();

            // Validate
            bool validRequest = await Validate(request, unitOfWork, result);
            if(!validRequest)
            {
                Ok(result);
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
                task.Finish = DateTime.Now.AddSeconds(60).Ticks;

                // Add to repository
                unitOfWork.Tasks.AddAsync(task);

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

                    // TODO: PERFORM WORK
                }
                else
                {
                    result.Error = Errors.TaskNotFinished;
                    return Ok(result);
                }
            }

            // Complete
            await unitOfWork.CompleteAsync();
            return Ok(result);
        }
    }
}
