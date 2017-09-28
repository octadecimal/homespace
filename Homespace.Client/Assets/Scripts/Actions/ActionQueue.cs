using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Homespace.Actions
{
    public class ActionQueue
    {
        private Stack<Type> queue;
        private GameController game;

        public ActionQueue(GameController game)
        {
            this.game = game;
            queue = new Stack<Type>();
        }

        public void Add(Type definition)
        {
            queue.Push(definition);
        }

        public void Execute()
        {
            queue.Reverse();
            ExecuteNext();
        }

        private void ExecuteNext()
        {
            if(queue.Count > 0)
            {
                Type definition = queue.Pop();
                Action action = (Action)Activator.CreateInstance(definition);

                action.Game = game;
                action.OnComplete += ExecuteNext;

                Debug.Log("Execute: " + definition);
                action.Execute();

                action.OnComplete -= ExecuteNext;
            }
        }
    }
}
