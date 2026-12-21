using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Units;

namespace Apis.Items.Accessories
{
    public class OldPostcard : Accessory
    {
        [LabelText("결속력 증가량")] public float amount;
        
        public override void Init()
        {
            base.Init();
            BonusStat.SetValue(ActorStatType.CDReduction,amount);
        }
    }
}