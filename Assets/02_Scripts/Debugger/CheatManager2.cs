using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Apis.Actors.Players;
using Apis.Items;
using Apis.Items.Accessories;
using Apis.Items.AttackItems.Weapons;
using Apis.Items.Inventories;
using Apis.Save;
using Apis.Skills.Players.SkillTrees;
using Apis.UI;
using Apis.UI.SubItems;
using Apis.UI.TabMenu;
using Apis.Utilities.Managers;

namespace Apis.Debugging
{

    public class CheatManager2 : UI_Scene
    {
        enum GameObjects
        {
            BaseLayer,WeaponPages,AccessoryPages,MagicPages
        }
        enum Inputs
        {
            WeaponInput,
            AccInput,
            SoulInput,
            LobbySoulInput,
            LevelInput
        }

        enum Buttons
        {
            Weapon,Accessory,InvenPreventBtn,Magic
        }

        enum Texts
        {
            InvenPreventToggleText
        }

        private Button weapon;
        private Button acc;
        private Button magic;
    
        private TMP_InputField weaponInput;
        private TMP_InputField accInput;
        private TMP_InputField soulInput;
        private TMP_InputField lobbySoulInput;
        private TMP_InputField levelInput;

        private UI_CheatWeaponPage weaponPages;
        private UI_CheatAccessoryPage accPages;
        private UI_CheatMagicPage magicPages;

        private GameObject baseLayer;

        public override void Init()
        {
            base.Init();
            Bind<TMP_InputField>(typeof(Inputs));
            Bind<Button>(typeof(Buttons));
            Bind<GameObject>(typeof(GameObjects));
            Bind<TextMeshProUGUI>(typeof(Texts));

            baseLayer = Get<GameObject>((int)GameObjects.BaseLayer);

            weaponPages = Get<GameObject>((int)GameObjects.WeaponPages).GetComponent<UI_CheatWeaponPage>();
            accPages = Get<GameObject>((int)GameObjects.AccessoryPages).GetComponent<UI_CheatAccessoryPage>();
            magicPages = Get<GameObject>((int)GameObjects.MagicPages).GetComponent<UI_CheatMagicPage>();
            weapon = GetButton((int)Buttons.Weapon);
            acc = GetButton((int)Buttons.Accessory);
            magic = GetButton((int)Buttons.Magic);
            weaponInput = Get<TMP_InputField>((int)Inputs.WeaponInput);
            accInput = Get<TMP_InputField>((int)Inputs.AccInput);
            soulInput = Get<TMP_InputField>((int)Inputs.SoulInput);
            lobbySoulInput = Get<TMP_InputField>((int)Inputs.LobbySoulInput);
            levelInput = Get<TMP_InputField>((int)Inputs.LevelInput);

            weaponInput.onSubmit.AddListener(x =>
            {
                if (int.TryParse(x,out int result))
                {
                    AddWeapon(result);
                }
            });
            accInput.onSubmit.AddListener(x =>
            {
                if (int.TryParse(x,out int result))
                {
                    AddAcc(result);
                }
            });
            soulInput.onSubmit.AddListener(x =>
            {
                if (int.TryParse(x,out int result))
                {
                    AddSoul(result);
                }
            });
            lobbySoulInput.onSubmit.AddListener(x =>
            {
                if (int.TryParse(x,out int result))
                {
                    AddLobbySoul(result);
                }
            });
            levelInput.onSubmit.AddListener(x =>
            {
                if (int.TryParse(x, out int result))
                {
                    GameManager.instance.Level = result;
                    GameManager.instance.Exp = 0;
                    levelInput.text = "";
                }
            });
            weapon.onClick.RemoveAllListeners();
            weapon.onClick.AddListener(OpenWeaponPage);
            acc.onClick.RemoveAllListeners();
            acc.onClick.AddListener(OpenAccPage);
            weaponPages.backButton.onClick.RemoveAllListeners();
            weaponPages.backButton.onClick.AddListener(CloseWeaponPage);
            accPages.backButton.onClick.RemoveAllListeners();
            accPages.backButton.onClick.AddListener(CloseAccPage);
            magic.onClick.RemoveAllListeners();
            magic.onClick.AddListener(OpenMagicPage);
            magicPages.backButton.onClick.RemoveAllListeners();
            magicPages.backButton.onClick.AddListener(CloseMagicPage);

            GetText((int)Texts.InvenPreventToggleText).text = UITab_Inventory.UsePrevent ? "인벤 이동 Off" : "인벤 이동 On";
            GetButton((int)Buttons.InvenPreventBtn)?.onClick.AddListener(() =>
            {
                UITab_Inventory.UsePrevent = !UITab_Inventory.UsePrevent;
                GetText((int)Texts.InvenPreventToggleText).text = UITab_Inventory.UsePrevent ? "인벤 이동 Off" : "인벤 이동 On";
            });
        }

        protected override void Activated()
        {
            base.Activated();
            soulInput.text = "";
            lobbySoulInput.text = "";
            baseLayer.SetActive(true);        
            weaponPages.gameObject.SetActive(false);
            accPages.gameObject.SetActive(false);
            magicPages.gameObject.SetActive(false);
        }

        protected override void Deactivated()
        {
            base.Deactivated();
            weaponPages.gameObject.SetActive(false);
            accPages.gameObject.SetActive(false);
            magicPages.gameObject.SetActive(false);
        }

        public void AddSoul(int amount)
        {
            soulInput.text = "";
            GameManager.instance.Soul += amount;
        }

        public void AddLobbySoul(int amount)
        {
            lobbySoulInput.text = "";
            GameManager.instance.LobbySoul += amount;
        }

        void OpenWeaponPage()
        {
            baseLayer.SetActive(false);
           weaponPages.gameObject.SetActive(true);
        }

        void CloseWeaponPage()
        {
            baseLayer.SetActive(true);
            weaponPages.gameObject.SetActive(false);
        }
        void OpenAccPage()
        {
            baseLayer.SetActive(false);

            accPages.gameObject.SetActive(true);
        }

        void CloseAccPage()
        {
            baseLayer.SetActive(true);
            accPages.gameObject.SetActive(false);

        }

        void OpenMagicPage()
        {
            baseLayer.SetActive(false);
            magicPages.gameObject.SetActive(true);
        }

        void CloseMagicPage()
        {
            baseLayer.SetActive(true);
            magicPages.gameObject.SetActive(false);
        }
        public void AddAcc(int index)
        {
            accInput.text = "";
            if (!AccessoryData.DataLoad.TryGetData(index, out var data)) return;
            // string n = LanguageManager.Str(data.accName);
            if (InvenManager.instance.Acc.IsFull(InvenType.Storage))
            {
                var pickUp = GameManager.Item.AccPickUp.CreateNew(data.accId);
                pickUp.transform.position = GameManager.instance.ControllingEntity.transform.position;
            }
            else
            {
                var acc = GameManager.Item.GetAcc(data.accId);
                InvenManager.instance.Acc.Add(acc, InvenType.Storage);
            }
        }

        public void AddWeapon(int index)
        {
            weaponInput.text = "";
            if (!WeaponData.DataLoad.TryGetWeaponData(index, out var data)) return;
        
            if (InvenManager.instance.AttackItem.IsFull(InvenType.Storage))
            {
                var pickUp = GameManager.Item.WeaponPickUp.CreateNew(data.weaponId);
                pickUp.transform.position = GameManager.instance.ControllingEntity.transform.position;
            }
            else
            {
                var wp = GameManager.Item.GetWeapon(data.weaponId);
                InvenManager.instance.AttackItem.Add(wp, InvenType.Storage);
            }
        }

        void AddSkillTree(int index)
        {
            //SkillTreeDatas.Activate(index);
        }

        void RemoveSkillTree(int index)
        {
            SkillTreeDatas.DeApplySkillTree(index);
        }

        public void ResetScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// 인벤토리 저장·불러오기 확인용 (테스트 씬 포함 어디서나).
        /// 파일은 건드리지 않고, 지금 인벤토리를 저장 데이터로 만든 뒤 비우고 그 데이터로 다시 채운다.
        /// 실제 슬롯 불러오기와 같은 코드(InvenSaveData.OnLoaded)를 탄다. 플레이어·스킬 트리 데이터는 그대로 둔다.
        /// </summary>
        public void InvenSaveLoadTest()
        {
            var data = new InvenSaveData();
            data.BeforeSave();
            int saved = data.WeaponsEquip.Count + data.WeaponsInven.Count + data.AccEquip.Count + data.AccInven.Count;
            data.OnLoaded();

            int loaded = 0;
            foreach (var inven in new[]
                     {
                         InvenManager.instance.AttackItem.Invens[InvenType.Equipment],
                         InvenManager.instance.AttackItem.Invens[InvenType.Storage],
                         InvenManager.instance.Acc.Invens[InvenType.Equipment],
                         InvenManager.instance.Acc.Invens[InvenType.Storage],
                     })
            {
                foreach (Item item in inven.Slots)
                {
                    if (item != null) loaded++;
                }
            }

            if (saved == loaded)
                Debug.Log($"[치트] 인벤 저장→불러오기: {saved}개 저장, {loaded}개 복원");
            else
                Debug.LogError($"[치트] 인벤 저장→불러오기: {saved}개 저장했는데 {loaded}개만 복원됨");
        }

        public void ResetPlayer()
        {
            var p  = GameManager.instance.Player;
            if(p == null) return;

            p.ForcedResetState();
        }

        public void ActivateSkills()
        {
            DataAccess.TaskData.ActivateTask(102);
            DataAccess.TaskData.ActivateTask(103);
            GameManager.instance.Player.ResetActiveSkill();
            GameManager.instance.Player.ResetPassiveSkill();

        }
    }
}
