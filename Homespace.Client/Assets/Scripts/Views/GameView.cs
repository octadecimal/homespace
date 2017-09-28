using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameView : MonoBehaviour
{
    public GameObject SquadSlots;

	void Start ()
    {
        SquadSlots = GameObject.FindGameObjectWithTag("SquadSlots");
        Debug.Assert(SquadSlots != null, "SquadSlots is null.");
	}
}
