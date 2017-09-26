using Homespace.Shared.Requests;
using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System;
using Assets.Scripts.Constants;

public class NetworkController : MonoBehaviour
{
    public string Endpoint;

	// Use this for initialization
	void Start ()
    {
        // Test!
        Request request = new Request();
        request.User = 1;
        Refresh(request);
	}

    public void Refresh(Request request)
    {
        Debug.Log("[NET] Sending refresh request...");
        StartCoroutine(Send("refresh", request));
    }

    private IEnumerator Send(string action, Request request)
    {
        DateTime startTime = DateTime.Now;

        // Headers
        Dictionary<string, string> headers = new Dictionary<string, string>();
        headers.Add("Content-Type", "application/json");

        // Data
        string json = JsonConvert.SerializeObject(request);
        byte[] bytes = Encoding.ASCII.GetBytes(json.ToCharArray());

        // Request
        WWW www = new WWW(Endpoint + "/" + action, bytes, headers);
        yield return www;

        // Response
        if(www.error != null)
        {
            Debug.Log("[NET] Error: " + www.error);
        }
        else
        {
            Debug.Log("[NET] Response received: length=" + www.text.Length + " time=" + (DateTime.Now - startTime));

            Result result;

            switch(action)
            {
                case "refresh":
                    result = JsonConvert.DeserializeObject<RefreshResult>(www.text);
                    NotificationManager.Broadcast(Notifications.RefreshResultReceived, result);
                    break;
            }
        }
    }
	
	// Update is called once per frame
	void Update ()
    {
		
	}
}
