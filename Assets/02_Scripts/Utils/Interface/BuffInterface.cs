using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Buffs.SubBuffs;
using Apis.Utilities.Units;

namespace Apis.Utilities
{
    public interface IImmunity
    {
        public ImmunityController ImmunityController { get; }
    }

    public interface IBuffUser : IImmunity,IMonoBehaviour
    {
        public SubBuffManager SubBuffManager { get; }
    }
}