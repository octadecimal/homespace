using Homespace.Shared.Models;
using Homespace.Shared.Results;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameModel : MonoBehaviour
{
    DateTime Time { get; set; }
    UserModel User { get; set; }
    IEnumerable<TaskModel> Tasks { get; set; }
    IEnumerable<ItemModel> Items { get; set; }
    IEnumerable<MineModel> Mines { get; set; }

    void Start ()
    {
		
	}

    public void Tick()
    {
        Time = Time.AddSeconds(1);
        NotificationManager.Broadcast(Notifications.Tick, Time);
    }

    public void UpdateFromRefreshResult(RefreshResult result)
    {
        Time = new DateTime(result.Time);
        User = result.User;
        Tasks = result.Tasks;
        Items = result.Items;
        Mines = result.Mines;

        foreach(TaskModel task in Tasks)
        {
            NotificationManager.Broadcast(Notifications.NewTask, task);
        }
    }
}
