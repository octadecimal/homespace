using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameView View;
    public GameModel Model;
    public NetworkController Network;
    public TasksController Tasks;
    public ActionsController Actions;

	void Start ()
    {
        // Get components
        View = GetComponent<GameView>();
        Model = GetComponent<GameModel>();
        Network = GetComponent<NetworkController>();
        Tasks = GetComponent<TasksController>();
        Actions = GetComponent<ActionsController>();

        // Assert
        Debug.Assert(View != null, "View is null.");
        Debug.Assert(Model != null, "Model is null.");
        Debug.Assert(Network != null, "Network is null.");
        Debug.Assert(Tasks != null, "Tasks is null.");
        Debug.Assert(Actions != null, "Actions is null.");

        // Subscribe notifications
        NotificationManager.Subscribe(Notifications.RefreshResultReceived, OnRefreshResultReceived);

        // Timer tick
        InvokeRepeating("Tick", 0.0f, 1.0f);

        //Actions.InitializeGame();
        StartCoroutine(Initialize());
    }

    IEnumerator Initialize()
    {
        yield return new WaitForEndOfFrame();
        Actions.InitializeGame();
    }

    void OnRefreshResultReceived(object arg = null)
    {
        RefreshResult result = (RefreshResult) arg;

        Model.UpdateFromRefreshResult(result);

        Actions.Refresh();
    }

    void Tick()
    {
        Model.Tick();
    }

    void Update ()
    {
		
	}
}
