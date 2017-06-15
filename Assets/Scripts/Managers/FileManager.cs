using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class FileManager
{
    /// <summary>
    /// Constructor.
    /// </summary>
    public FileManager()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="model"></param>
    public void Load(GameModel model)
    {

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="model"></param>
    public void Save(GameModel model)
    {
        string json = JsonUtility.ToJson(model);

        Debug.Log(json);
    }
}