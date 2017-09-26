using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes
{
    public class Recipe
    {
        public int Id { get; protected set; }
        public short[] Materials { get; protected set; }
        public int[] Quantities { get; protected set; }
    }
}
