using System;
using System.Collections;using System.Collections.Generic;using UnityEngine;public class TestManager{    /// <summary>    /// Game manager reference.    /// </summary>    GameManager manager;    /// <summary>    /// Game model reference    /// </summary>    GameModel model;    /// <summary>    /// Constructor.    /// </summary>    /// <param name="manager"></param>    /// <param name="model"></param>    public TestManager(GameManager manager, GameModel model)    {        this.manager = manager;        this.model = model;        NotificationManager.Subscribe(TestNotifications.AddItem, OnAddItem);    }

    /// <summary>
    /// Test item add button clicked.
    /// </summary>
    /// <param name="arg"></param>
    private void OnAddItem(object arg)
    {
        // Test: Create iron
        Item iron1 = new Item(ItemCategory.Resource, ItemType.Iron, 100);
        // Add iron to inventory
        model.Inventory.Add(iron1);    }
}