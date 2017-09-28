using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject ShipView;

    private GameModel model;
    private NetworkController network;
    private TasksController tasks;

	void Start ()
    {
        // Get components
        model = GetComponent<GameModel>();
        network = GetComponent<NetworkController>();
        tasks = GetComponent<TasksController>();

        // Subscribe notifications
        NotificationManager.Subscribe(Notifications.RefreshResultReceived, OnRefreshResultReceived);

        // Timer tick
        InvokeRepeating("Tick", 0.0f, 1.0f);
	}

    void OnRefreshResultReceived(object arg = null)
    {
        RefreshResult result = (RefreshResult) arg;
        model.UpdateFromRefreshResult(result);
    }

    void Tick()
    {
        model.Tick();
    }

    void Update ()
    {
		
	}
}
