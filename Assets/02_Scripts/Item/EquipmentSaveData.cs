using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Items
{


    public class EquipmentSaveData
    {
        public int ItemId;
        public int slotIndex;
    
        public virtual void OnItemSave()
        {
        
        }

        public virtual void OnItemLoad()
        {
        
        }
    }
}
