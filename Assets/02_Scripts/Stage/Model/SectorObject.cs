using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Maps;
using Apis.Save;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Stages
{

    public class SectorObject : SerializedMonoBehaviour
    {
        [ReadOnly] public Guid guid;
        private Sector _sector;
        private Sector Sector => _sector ??= transform.root.GetComponentInChildren<Sector>(true);

        public Action OnActive;
        private void Awake()
        {
            if (Sector != null && Sector.sectorObjects.ContainsKey(this))
            {
                guid = Sector.sectorObjects[this];
            }
            else
            {
                guid = Guid.Empty;
            }
        
            // 고정 sector object인데, 미리 먹은 경우
            if (GameManager.Save.currentSlotData.SectorSaveData.objectObtained.Contains(guid.ToString()))
            {
                gameObject.SetActive(false);
            }
        }

        public void Activate()
        {
            if (guid != Guid.Empty)
            {
                Map.instance.ObtainedObject(guid.ToString());
                GameManager.Save.currentSlotData.SectorSaveData.objectObtained.Add(guid.ToString());
                OnActive?.Invoke();
            }
        }
    }
}
