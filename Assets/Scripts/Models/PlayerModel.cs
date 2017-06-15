using System;using System.Collections;using System.Collections.Generic;using UnityEngine;[Serializable]public class PlayerModel{
    /// <summary>
    /// Game model reference.
    /// </summary>
    /// <returns></returns>    private GameModel model;

    /// <summary>    /// Player name.    /// </summary>    public string Name;    /// <summary>
    /// Number of total inventory slots.
    /// </summary>    public int InventorySlots = 12;    /// <summary>    /// Constructor.    /// </summary>    public PlayerModel(GameModel model)    {        this.model = model;    }}