using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;
using Homespace.Server.Results;
using Homespace.Server.Api;
using Homespace.Server.Repositories;
using Homespace.Server.Requests;
using Homespace.Shared.Constants;
using Homespace.Server.Factories;

namespace Homespace.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/Mine")]
    public class MineController : HomespaceController
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="context"></param>
        public MineController(HomespaceDbContext context) : base(context)
        {

        }

        // POST: api/Mine
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]MineRequest request)
        {
            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(context);
            MiningResult result = new MiningResult();

            // Validate
            bool validRequest = await Validate(request, unitOfWork, result);
            if (!validRequest)
            {
                return Ok(result);
            }

            // Get entities
            DbTask task = await unitOfWork.Tasks.GetTaskAsync(user.Id, request.Slot, TaskTypes.Mining);
            DbMine mine = await unitOfWork.Mines.GetAsync(request.Mine);

            // Verify and sanitize
            if(mine == null)
            {
                result.Error = Errors.MineNotFound;
                return Ok(result);
            }
            else if (mine.User != user.Id)
            {
                result.Error = Errors.MineNotFound;
                return Ok(result);
            }
            else if(request.Runs <= 0)
            {
                result.Error = Errors.InvalidRunCount;
                return Ok(result);
            }
            else if(request.Runs > mine.Resource0Quantity+mine.Resource1Quantity+mine.Resource2Quantity)
            {
                request.Runs = mine.Resource0Quantity + mine.Resource1Quantity + mine.Resource2Quantity;
            }

            // Handle action
            if(request.Action == "start")
            {
                // Check if task does not already exist at slot
                if (task != null)
                {
                    result.Error = Errors.SlotNotEmpty;
                    return Ok(result);
                }

                // Create db task
                task = new DbTask();
                task.User = request.User;
                task.Type = TaskTypes.Mining;
                task.Slot = request.Slot;
                task.Start = DateTime.Now.Ticks;
                task.Finish = DateTime.Now.AddSeconds(1 * request.Runs).Ticks;
                task.Result = request.Runs;

                // Add task to repository
                await unitOfWork.Tasks.AddAsync(task);

                // Attach task to result
                result.Task = task;
            }
            else if(request.Action == "finish")
            {
                // Ensure task exists in slot
                if (task == null)
                {
                    result.Error = Errors.SlotIsEmpty;
                    return Ok(result);
                }

                // Perform mining
                ItemFactory factory = new ItemFactory(user, unitOfWork.Items);
                result.Items = await factory.MineAsync(mine, task.Result);

                // Remove mine if all resources mined
                if(mine.Resource0Quantity + mine.Resource1Quantity + mine.Resource2Quantity == 0)
                {
                    unitOfWork.Mines.Remove(mine);
                }

                // Remove task
                unitOfWork.Tasks.Remove(task);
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
