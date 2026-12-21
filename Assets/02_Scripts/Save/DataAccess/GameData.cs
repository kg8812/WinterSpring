using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Save
{
    public class GameData
    {
        public GameSaveData Data => GameManager.Save.GetData(PersistentDataKeys.DataTypes.GameData) as GameSaveData;

        public void Save()
        {
            GameManager.Save.SaveData(SaveManager.SaveType.Persistent,PersistentDataKeys.GetKey(PersistentDataKeys.DataTypes.GameData));
        }
    }
}