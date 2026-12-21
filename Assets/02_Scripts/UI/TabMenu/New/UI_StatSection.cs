using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{

    public class UI_StatSection : MonoBehaviour
    {
        public ActorStatType statType;
        public TextMeshProUGUI title;
        public TextMeshProUGUI baseStat;
        public TextMeshProUGUI bonusStat;
    
        private void OnEnable()
        {
            Player player = GameManager.instance.Player;
        
            string titleText = Utils.GetStatText(statType);
            title.text = titleText;
        }
    }
}
