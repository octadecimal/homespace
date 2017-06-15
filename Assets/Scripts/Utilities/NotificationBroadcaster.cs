using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotificationBroadcaster : MonoBehaviour
{
    public string Notification;

    public void Broadcast()
    {
        NotificationManager.Broadcast(Notification);
    }
}
