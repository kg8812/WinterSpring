using Sirenix.OdinInspector;
using Apis.Stages.ItemDrops;
using Apis.Utilities;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;

namespace Apis.Actors.Monsters
{
    public partial class Monster
    {
        protected override void Start()
        {
            // TODO: 나중에 무조건 pool로 가져와서만 플레이 한다면, 없어도 되는 코드.
            if (isAlreadyCreated)
            {
                Init(MonsterModel.monsterDict[monsterId]);
            }
            
            OnActivate.Invoke(this);
            
            base.Start();
        }
        
        [Button(ButtonSizes.Large)]
        public void GetMonsterDataFromJson()
        {
            new DatabaseManager().Init();
            this.MonsterData = MonsterModel.monsterDict[monsterId];
            GetComponent<ItemDropper>().DropperId = MonsterModel.monsterDict[monsterId].dropIndex;
            StatManager.BaseStat.Set(ActorStatType.MaxHp,MonsterData.maxHp);
            StatManager.BaseStat.Set(ActorStatType.Atk,MonsterData.atkPower);
            StatManager.BaseStat.Set(ActorStatType.MoveSpeed, MonsterData.moveSpeed);
            curHp = MonsterData.maxHp;
        }
    }
}