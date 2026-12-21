using UnityEngine;
using UnityEngine.UI;
using Apis.Skills;
using Apis.UI.Elements;

namespace Apis.UI.TabMenu
{

        public class SkillSlot: UIAsset_Toggle
        {
            [SerializeField] private Image itemImg;
            public Skill CurSkill { get; set; }
        
            public void UpdateSkill()
            {
                if (CurSkill == null)
                {
                    itemImg.gameObject.SetActive(false);
                    return;
                }
            
                itemImg.gameObject.SetActive(true);
                itemImg.sprite = CurSkill.SkillImage;
            }
        }
}
