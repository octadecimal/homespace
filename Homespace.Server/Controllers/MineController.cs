using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;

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
        public void Post([FromBody]string value)
        {

        }
    }
}
