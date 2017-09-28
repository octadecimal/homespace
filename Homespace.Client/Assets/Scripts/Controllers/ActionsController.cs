using Homespace.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ActionsController : MonoBehaviour
{
    public GameObject Game;
    private ActionQueue queue;

    private void Start()
    {
        Debug.Assert(Game != null, "Game reference is null.");
        queue = new ActionQueue(Game.GetComponent<GameController>());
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
        queue.Add(type);
    }

    private void Execute()
    {
        queue.Execute();
    }
}
