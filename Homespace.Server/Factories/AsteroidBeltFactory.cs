using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Factories
{
    public class AsteroidBeltFactory
    {
        private DbUser user;

        public AsteroidBeltFactory(DbUser user)
        {
            this.user = user;

            Build();
        }

        public void Build()
        {
            
        }
    }
}
