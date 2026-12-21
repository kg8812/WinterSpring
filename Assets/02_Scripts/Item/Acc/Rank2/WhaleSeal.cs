using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Actors;
using Apis.Buffs.SubBuffs;
using Apis.Utilities;
using Apis.Utilities.Units;
using EventType = Apis.Utilities.EventType;

namespace Apis.Items.Accessories
{
    public class WhaleSeal : Accessory
    {
        protected override void OnEquip(IMonoBehaviour user1)
        {
            base.OnEquip(user1);
            user?.AddEvent(EventType.OnAttackSuccess,ApplyPoison);
        }

        protected override void OnUnEquip()
        {
            base.OnUnEquip();
            user?.RemoveEvent(EventType.OnAttackSuccess,ApplyPoison);
        }

        void ApplyPoison(EventParameters param)
        {
            if (Mathf.Approximately(user.Barrier, 0)) return;
            
            if(param?.target is Actor target)
            {
                target.AddSubBuff(user,SubBuffType.Debuff_Poison);
            }
        }
    }
}