using Homespace.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ActionsController : MonoBehaviour
{
    private ActionQueue queue;

    public ActionsController()
    {

    }

    private void Start()
    {
        Debug.Log("[ActionsController] Started.");
        Debug.Assert(GetComponent<GameController>() != null, "Game controller is null.");
        queue = new ActionQueue(GetComponent<GameController>());
    }

    public void InitializeGame()
    {
        Add(typeof(ASendRefreshRequest));

        Execute();
    }

    public void Refresh()
    {
        Debug.Log("[ActionsController] Refresh");

        Add(typeof(ACreateSquadSlots));

        Execute();
    }

    private void Add(Type type)
    {
        Debug.Log("LOL ADD");
        Debug.Assert(type != null, "Passed null action type.");
        queue.Add(type);
    }

    private void Execute()
    {
        queue.Execute();
    }
}
