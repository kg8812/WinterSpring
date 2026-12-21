using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Actors.Players
{

    public partial class Player
    {
        static void UnEquipSkills(Player player)
        {
            player.ChangeActiveSkill(null);
            player.ChangePassiveSkill(null);
        }
    }
}
