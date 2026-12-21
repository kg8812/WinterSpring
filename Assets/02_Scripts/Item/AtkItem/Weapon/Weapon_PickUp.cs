using UnityEngine;
using UnityEngine.Events;
using Apis.Items.Inventories;
using Apis.Stages;
using Apis.Stages.ItemDrops;
using Apis.UI.Hud;
using Apis.Utilities.Managers;

namespace Apis.Items.AttackItems.Weapons
{
    public class Weapon_PickUp : DropItem
    {
        // 무기 픽업 클래스

        // 획득할 무기
        Weapon weapon;
        public Weapon Weapon => weapon;
        private SpriteRenderer render;
        
        [HideInInspector] public UnityEvent<Weapon_PickUp> OnCollect = new();

        // public string weaponName;
        public int weaponId;
        private SectorObject _sectorObj;
        
        private void Awake()
        {
            isInteractable = true;
            render = GetComponent<SpriteRenderer>();
            _sectorObj = GetComponent<SectorObject>();
        }

        public override void InvokeInteraction()
        {
            if (weapon == null)
            {
                weapon = GameManager.Item.GetWeapon(weaponId);
            }
            InvenManager.instance.AttackItem.Add(weapon, InvenType.Storage);
            OnCollect.Invoke(this);
            GameManager.Item.WeaponPickUp.Return(this);
            GameManager.UI.CreateUI("UI_ItemPopup", UIType.Main).GetComponent<UI_ItemPopUp>().Init(weapon);
        
            if (_sectorObj != null)
            {
                _sectorObj.Activate();
            }
        }

        // 획득할 무기 넣기
        public void CreateNew(Weapon weapon)
        {
            if (weapon == null) return;
            
            this.weapon = GameManager.Item.Weapon.CreateNew(weapon.ItemId);
            if (this.weapon == null) return;
                
            this.weapon.SetParent(transform);
            render.sprite = this.weapon.Image;
        }
       
        public void CreateAlready(Weapon weapon)
        {
            this.weapon = weapon;
            if (weapon != null)
            {
                weapon.SetParent(transform);
            }
        }
        

        protected override void ReturnObject(SceneData _)
        {
            weapon = null;
            GameManager.Item.WeaponPickUp.Return(this);
        }

        protected override void OnDisable()
        { 
            base.OnDisable();
            OnCollect.RemoveAllListeners();
        }
    }
}
