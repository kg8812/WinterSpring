using Apis.Utilities.DesignPatterns;
namespace Apis.Actors.Monsters
{
    public interface ICommonMonsterState<T>: IState<T>
    {
        void OnCancel();
    }
}