using System.Collections.Generic;

namespace Apis.Save
{
    
    public class GameSaveData : ISaveData
    {
        public bool IsFirstGame = true;

        public List<SlotInfoSaveData> SlotDatas = new();

        public void OnLoaded()
        {
        }

        public void Initialize()
        {
            SlotDatas = new();
        }

        public void BeforeSave()
        {
        }
        
    }
}