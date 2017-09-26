using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;
using Homespace.Server.Api;
using Homespace.Server.Repositories;
using Homespace.Server.Results;
using Homespace.Shared.Requests;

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

            // Complete
            await unitOfWork.CompleteAsync();
            return Ok(result);
        }
    }
}
