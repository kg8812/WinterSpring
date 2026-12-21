using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Units;

namespace Apis.Items.Accessories
{
    public class BrushSet : Accessory
    {
        [LabelText("회복 증가량")] public float healRate;

        public override void Init()
        {
            base.Init();
            BonusStat.SetValue(ActorStatType.HealRate, healRate);
        }
    }
}