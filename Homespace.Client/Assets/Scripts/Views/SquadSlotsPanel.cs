using Homespace.Shared.Models;
using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadSlotsPanel : MonoBehaviour
{
    public GameObject Prefab;

	void Start ()
    {
        
	}

    public void Build(GameModel model)
    {
        // Create slot buttons
        for (int i = 0; i < model.User.SquadSlots; i++)
        {
            // Create
            GameObject prefab = Instantiate(Prefab, this.transform);
            SquadSlot script = prefab.GetComponent<SquadSlot>();
            script.Id = i;

            // Search for tasks
            foreach (TaskModel task in model.Tasks)
            {
                // Ignore crafting tasks
                if (task.Type < 4)
                {
                    if (task.Slot == i)
                    {
                        script.AttachTask(task);
                    }
                }
            }
        }
    }
}
