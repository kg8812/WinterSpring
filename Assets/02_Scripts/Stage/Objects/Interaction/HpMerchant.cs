using System;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Stages.ItemDrops;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{

    [RequireComponent(typeof(ItemDropper))]
    [RequireComponent(typeof(Interaction))]
    public class HpMerchant : MonoBehaviour,IOnInteract
    {
        public Func<bool> InteractCheckEvent { get; set; }

        ItemDropper _dropper;
        public int hpCost;

        private void Awake()
        {
            _dropper = GetComponent<ItemDropper>();
        }

        public void OnInteract()
        {
            if (GameManager.instance.Player.CurHp <= hpCost) return;

            GameManager.instance.Player.CurHp -= hpCost;
            _dropper.Drop();
        }
    }
}
