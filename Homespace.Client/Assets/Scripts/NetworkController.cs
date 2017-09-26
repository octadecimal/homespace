using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkController : MonoBehaviour
{
    public string Endpoint;

	// Use this for initialization
	void Start ()
    {
        Debug.Log("Sending...");
        //StartCoroutine(Send());
	}

    public IEnumerator Send(string action)
    {
        Dictionary<string, string> postHeader = new Dictionary<string, string>();
        postHeader.Add("Content-Type", "application/json");

        string json = "{ \"user\": 1, \"action\": \"finish\", \"slot\": 1 }";

        byte[] pData = Encoding.ASCII.GetBytes(json.ToCharArray());

        WWW request = new WWW("http://homespace-dev.azurewebsites.net/api/explore/", pData, postHeader);

        yield return request;

        if(request.error != null)
        {
            Debug.Log("ERROR: "+request.error);
        }
        else
        {
            //object j = JsonUtility.FromJson<string>(request.text);
            //Debug.Log("Received: " + j["error"]);
        }
    }
	
	// Update is called once per frame
	void Update ()
    {
		
	}
}
