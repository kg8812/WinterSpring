using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Items.AttackItems.Weapons
{

    [CreateAssetMenu(fileName = "WeaponSlotData",menuName = "Scriptable/Datas/WeaponSlotData")]

    public class WeaponSlotData : ScriptableObject
    {
        public int WeaponId;
    }
}
