using Apis.Actors.Players.States;
namespace Apis.Actors.Monsters
{
    public enum MonsterAttackType{
        Melee,
        Range
    }

    public interface IMonsterAtk
    {
        void Attack();
    }
}
