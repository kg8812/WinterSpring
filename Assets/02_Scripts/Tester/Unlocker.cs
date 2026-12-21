using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Save;

namespace Apis.Testing
{
    public class Unlocker: MonoBehaviour
    {
        public CodexData.CodexType codexType;
        public int id;

        [Button(ButtonSizes.Medium)]
        public void UnLock()
        {
            DataAccess.Codex.UnLock(codexType, id);
        }
    }
}