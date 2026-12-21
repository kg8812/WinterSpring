using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Data
{
    public class LevelDatabase : Database
    {
        private static Dictionary<int, LevelDataType> levelDict;

        public override void ProcessDataLoad()
        {
            levelDict = GameManager.Data.GetDataTable<LevelDataType>(DataTableType.Level)
                .ToDictionary(x => x.Value.index, x => x.Value);
        }

        public static LevelDataType GetLevelData(int level)
        {
            return levelDict.GetValueOrDefault(level);
        }
    }
}