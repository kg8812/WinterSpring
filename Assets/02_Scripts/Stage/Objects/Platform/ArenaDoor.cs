using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{
    public class ArenaDoor : Door
    {
        protected override void Start()
        {
            GameManager.instance.whenArenaStateChanged.AddListener(MoveDoor);
        }
    }
}