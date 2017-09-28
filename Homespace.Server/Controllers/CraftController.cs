using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;
using Homespace.Server.Api;
using Homespace.Server.Repositories;
using Homespace.Shared.Results;
using Homespace.Shared.Requests;
using Homespace.Shared.Constants;
using Homespace.Server.Factories;

namespace Homespace.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/Craft")]
    public class CraftController : HomespaceController
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="context"></param>
        public CraftController(HomespaceDbContext context) : base(context)
        {

        }

        // POST: api/Craft
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]CraftRequest request)
        {
            // Start unit of work
            IUnitOfWork unitOfWork = new UnitOfWork(context);
            CraftingResult result = new CraftingResult();

            // Validate
            bool validRequest = await Validate(request, unitOfWork, result);
            if (!validRequest)
            {
                return Ok(result);
            }

            // Handle action
            if(request.Action == "start")
            {
                // Create factory
                ShipFactory factory = new ShipFactory(user, unitOfWork.Items);

                // Create ship
                DbShip ship = await factory.CreateAsync(request.Type);

                // Check if creation successful
                if(ship == null)
                {
                    result.Error = Errors.InsufficientMaterials;
                    return Ok(result);
                }

                // Attach to result
                result.Item = ship;
            }
            else if(request.Action == "finish")
            {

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
