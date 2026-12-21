using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors;

namespace Apis.Testing
{
    public class CCTester: MonoBehaviour
    {
        public Actor actor;

        [Button(ButtonSizes.Large)]
        public void CCGive()
        {
            // actor.AnimPauseOn();
            //actor.MoveCCOn();
        }
        
        [Button(ButtonSizes.Gigantic)]
        public void CCOff()
        {
            // actor.AnimPauseOff();
            //actor.MoveCCOff();
        }
    }
}