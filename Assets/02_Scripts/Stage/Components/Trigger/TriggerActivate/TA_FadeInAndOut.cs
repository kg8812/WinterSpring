using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.UI;

namespace Apis.Stages.Components
{

    public class TA_FadeInAndOut : ITriggerActivate
    {
    
        public TA_FadeInAndOut()
        {
        }
        public void Activate()
        {
            FadeManager.instance.Fading(null,null,0.3f);
        }
    }
}
