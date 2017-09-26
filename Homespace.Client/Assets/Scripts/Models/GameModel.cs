using Homespace.Shared.Models;
using Homespace.Shared.Results;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameModel : MonoBehaviour
{
    UserModel User { get; set; }
    IEnumerable<TaskModel> Tasks { get; set; }
    IEnumerable<ItemModel> Items { get; set; }
    IEnumerable<MineModel> Mines { get; set; }

    void Start ()
    {
		
	}

    public void UpdateFromRefreshResult(RefreshResult result)
    {
        User = result.User;
        Tasks = result.Tasks;
        Items = result.Items;
        Mines = result.Mines;
    }
}
