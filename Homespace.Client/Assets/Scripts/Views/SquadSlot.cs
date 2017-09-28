using Homespace.Shared.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadSlot : MonoBehaviour
{
    public int Id;

    private TaskModel task;

	// Use this for initialization
	void Start ()
    {
        NotificationManager.Subscribe(Notifications.Tick, OnTick);
	}
	
	void OnTick(object arg)
    {
        DateTime time = (DateTime)arg;
	}

    public void AttachTask(TaskModel task)
    {
        Debug.Log("[SquadSlot "+Id+"] Attached task: "+task.Id);

        this.task = task;
    }
}
