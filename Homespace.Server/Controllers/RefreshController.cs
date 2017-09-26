using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;
using Homespace.Server.Results;
using Homespace.Server.Api;
using Homespace.Shared.Requests;
using Homespace.Server.Repositories;

namespace Homespace.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/Refresh")]
    public class RefreshController : HomespaceController
    {
        public RefreshController(HomespaceDbContext context) : base(context)
        {

        }

        // POST: api/Refresh
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]RefreshRequest request)
        {
            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(context);
            RefreshResult result = new RefreshResult();

            // Validate
            bool validRequest = await Validate(request, unitOfWork, result);
            if (!validRequest)
            {
                return Ok(result);
            }

            // Get entities
            result.User = user;
            result.Time = DateTime.Now.Ticks;
            result.Tasks = unitOfWork.Tasks.GetAllTasks(user.Id);
            result.Mines = unitOfWork.Mines.GetAllMines(user.Id);
            result.Items = unitOfWork.Items.GetAllItems(user.Id);

            // Complete
            await unitOfWork.CompleteAsync();
            return Ok(result);
        }
    }
}
