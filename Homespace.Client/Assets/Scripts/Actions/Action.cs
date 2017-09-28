using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Homespace.Actions
{
    public delegate void Complete();

    public class Action : IDisposable
    {
        public GameController Game;
        public event Complete OnComplete;

        public Action()
        {

        }

        public virtual void Dispose()
        {

        }

        public virtual void Execute()
        {

        }

        public void Complete()
        {
            OnComplete();
        }
    }
}
