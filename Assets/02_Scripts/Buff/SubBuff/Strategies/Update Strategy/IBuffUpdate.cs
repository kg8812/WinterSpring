using System.Collections.Generic;
using Apis.Utilities.DesignPatterns;

namespace Apis.Buffs.SubBuffs
{
    public interface IBuffUpdate : IObserver<List<SubBuff>>
    {
        public void Update();
    }
}