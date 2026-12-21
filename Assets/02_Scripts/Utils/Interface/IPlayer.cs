using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Utilities
{

    public interface IPlayer : IMonoBehaviour
    {
        void CorrectingPlayerPosture(bool isLanding = true);
    }
}
