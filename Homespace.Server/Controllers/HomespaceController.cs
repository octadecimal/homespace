using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Homespace.Server.Models;
using Homespace.Server.Api;
using Homespace.Shared.Results;
using Homespace.Shared.Requests;
using Homespace.Shared.Constants;

namespace Homespace.Server.Controllers
{
    public class HomespaceController : Controller
    {
        protected readonly HomespaceDbContext context;
        protected DbUser user;

        public HomespaceController(HomespaceDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> Validate(Request request, IUnitOfWork unitOfWork, Result result)
        {
            // Get user
            user = await unitOfWork.Users.GetAsync(request.User);

            // Validate user
            if (user == null)
            {
                result.Error = Errors.UserNotFound;
                return false;
            }

            // Valid, return true
            return true;
        }
    }
}
