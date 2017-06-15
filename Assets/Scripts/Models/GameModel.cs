using System;using System.Collections;using System.Collections.Generic;using UnityEngine;public class GameModel{    /// <summary>    /// Player model.    /// </summary>    public PlayerModel Player;    /// <summary>    /// Inventory model.    /// </summary>    public InventoryModel Inventory;

    /// <summary>
    /// Number of total inventory slots allowed.
    /// </summary>
    public int InventorySlots;

    /// <summary>    /// Constructor.    /// </summary>    public GameModel()    {        Player = new PlayerModel(this);        Inventory = new InventoryModel(this);    }
}