using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using Apis.Actors.Players;
using Apis.Save;
using Apis.Skills;
using Apis.UI.Elements;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{

    public class UI_SkillInfo : UI_Popup
    {
        public UI_SkillList activeList;
        public UI_SkillList passiveList;
        UI_NavigationController navigation;
    
        public Dictionary<PlayerType, Sprite> icons = new();
        public Image playerIcon;
        public TextMeshProUGUI playerText;
        public SkillSlot activeSlot;
        public SkillSlot passiveSlot;
    
        public override void Init()
        {
            base.Init();
            navigation = GetComponent<UI_NavigationController>();
        }

        public override void TryActivated(bool force = false)
        {
            base.TryActivated(force);
            ActiveSkill activeSkill = GameManager.instance.Player.ActiveSkill;
            PassiveSkill passiveSkill = GameManager.instance.Player.PassiveSkill;

            activeSlot.CurSkill = activeSkill;
            passiveSlot.CurSkill = passiveSkill;
        
            activeSlot.UpdateSkill();
            passiveSlot.UpdateSkill();
            activeList.Set(activeSkill);
            passiveList.Set(passiveSkill);
            navigation.Activate();
            Player player = GameManager.instance.Player;
        
            playerIcon.sprite = icons[player.playerType];
            int _nameId = player.playerType switch
            {
                PlayerType.Ine => 1010011,
                PlayerType.Jingburger => 1010012,
                PlayerType.Lilpa => 1010013,
                PlayerType.Jururu => 1010014,
                PlayerType.Gosegu => 1010015,
                PlayerType.Viichan => 1010016,
                _ => 1010815
            };

            playerText.text = LanguageManager.Str(_nameId);
        }
    
        public override void TryDeactivated(bool force = false)
        {
            base.TryDeactivated(force);
            navigation.Deactivate();
        }


        public override void Control()
        {
            base.Control();

            if (InputManager.Pressed(Define.UIKey.Left))
            {
                if ((UI_SkillList)navigation.CurrentNavigatable == activeList)
                {
                    activeList.equipSkillInfo.PlayVideo();
                }
            }
            else if (InputManager.Pressed(Define.UIKey.Right))
            {
                if ((UI_SkillList)navigation.CurrentNavigatable == passiveList)
                {
                    passiveList.equipSkillInfo.PlayVideo();
                }
            }
            navigation.Control();

        }

    }
}
