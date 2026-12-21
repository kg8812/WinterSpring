using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Utilities.Managers;

namespace Apis.Utilities.Units
{
    [FoldoutGroup("기획쪽 수정 변수들")]
    [TabGroup("기획쪽 수정 변수들/group1", "기본 스탯")]
    [Serializable][HideLabel]
    public class StatManager
    {
        public StatManager()
        {
            
        }
        public StatManager(StatManager other)
        {
            _baseStat = other._baseStat;
            _bonusStat = other._bonusStat;
        }
        [SerializeField] protected BaseStat _baseStat;
        public virtual BaseStat BaseStat
        {
            get => _baseStat;
            set => _baseStat = value;
        }

        public delegate BonusStat StatEvent();
        private event StatEvent bonusStatEvent;
        public event StatEvent BonusStatEvent
        {
            add
            {
                bonusStatEvent -= value;
                bonusStatEvent += value;
            }
            remove => bonusStatEvent -= value;
        }
   

        private BonusStat _bonusStat;
        BonusStat _temp;
        public BonusStat BonusStat
        {
            get
            {
                _bonusStat ??= new();

                _temp ??= new();
                _temp.Reset();
                _temp += _bonusStat;
                if (bonusStatEvent != null)
                {
                    foreach (var ev in bonusStatEvent.GetInvocationList())
                    {
                        if (ev is StatEvent st)
                            _temp += st();
                    }
                }
                return _temp;
            }
        }
        
        private Dictionary<ActorStatType, IStatCalculator> _statStrategies;

        public Dictionary<ActorStatType, IStatCalculator> StatStrategies
        {
            get
            {
                if (_statStrategies == null)
                {
                    _statStrategies = new();
                    foreach (ActorStatType x in Utils.StatTypes)
                    {
                        _statStrategies.Add(x, new BasicStatStrategy(this));
                    }
                }

                return _statStrategies;
            }
        }
        
        private HashSet<ActorStatType> _calculatingStats = new();
        
        public void AddStat(ActorStatType statType, float amount, ValueType type)
        {
            switch (type)
            {
                case ValueType.Value:
                    _bonusStat.AddValue(statType, amount);
                    break;
                case ValueType.Ratio:
                    _bonusStat.AddRatio(statType, amount);
                    break;
            }
        }
        public float GetFinalStat(ActorStatType statType)
        {
            if (!_calculatingStats.Add(statType))
                return 0; // 또는 BaseStat만 반환

            float result = StatStrategies[statType].GetFinalStat(statType);
            _calculatingStats.Remove(statType);

            return result;
        }
    }

    public class PlayerStatManager : StatManager
    {
        public override BaseStat BaseStat
        {
            get
            {
                return _baseStat + GameManager.Save.currentSlotData?.GrowthSaveData?.Player?.baseStat;
            }
        }

        public PlayerStatManager(StatManager other) : base(other)
        {
        }
    }
}