using Assets.Scripts.Constants;
using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject ShipView;

    private GameModel model;
    private NetworkController network;

	void Start ()
    {
        // Get components
        model = GetComponent<GameModel>();
        network = GetComponent<NetworkController>();

        // Subscribe notifications
        NotificationManager.Subscribe(Notifications.RefreshResultReceived, OnRefreshResultReceived);
	}

    void OnRefreshResultReceived(object arg = null)
    {
        RefreshResult result = (RefreshResult) arg;
        model.UpdateFromRefreshResult(result);
    }


    void Update ()
    {
		
	}
}
