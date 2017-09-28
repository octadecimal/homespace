using Homespace.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class TasksController : MonoBehaviour
{
    GameModel model;
    List<TaskModel> tasks;

    void Start()
    {
        tasks = new List<TaskModel>();
        model = gameObject.GetComponent<GameModel>();

        NotificationManager.Subscribe(Notifications.NewTask, OnNewTask);
        NotificationManager.Subscribe(Notifications.Tick, OnTick);
    }

    void OnNewTask(object arg)
    {
        TaskModel task = (TaskModel)arg;
        tasks.Add(task);
    }

    void OnTick(object arg)
    {
        DateTime time = (DateTime)arg;

        foreach(TaskModel task in tasks)
        {
            UpdateTask(task, time);
        }
    }

    void UpdateTask(TaskModel task, DateTime time)
    {
        if(!task.Complete)
        { 
            DateTime startTime = new DateTime(task.Start);
            DateTime finishTime = new DateTime(task.Finish);

            double totalTicks = task.Finish - task.Start;
            double currentTicks = time.Ticks - task.Start;

            double progress = Math.Min(1, currentTicks/totalTicks);

            Debug.Log(task.Id + " -> " + progress);

            if(progress >= 1)
            {
                task.TriggerComplete();
            }
        }
    }
}
