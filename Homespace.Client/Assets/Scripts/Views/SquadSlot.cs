using Homespace.Shared.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadSlot : MonoBehaviour
{
    public int Id;

    private TaskModel task;
    private GameObject iconReady;

	// Use this for initialization
	void Start ()
    {
        NotificationManager.Subscribe(Notifications.Tick, OnTick);

        iconReady = gameObject.transform.Find("RightButton/IconReady").gameObject;
        iconReady.SetActive(false);
    }
	
	void OnTick(object arg)
    {
        DateTime time = (DateTime)arg;

        if(task != null)
        {
            if(task.Complete)
            {
                iconReady.SetActive(true);
            }
            else
            {
                iconReady.SetActive(false);
            }
        }
	}

    public void AttachTask(TaskModel task)
    {
        Debug.Log("[SquadSlot "+Id+"] Attached task: "+task.Id);

        this.task = task;
    }
}
