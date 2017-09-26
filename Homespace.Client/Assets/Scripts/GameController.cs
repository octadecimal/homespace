using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject ShipView;

    private NetworkController network;

	void Start ()
    {
        network = GetComponent<NetworkController>();
	}
	
	void Update ()
    {
		
	}
}
