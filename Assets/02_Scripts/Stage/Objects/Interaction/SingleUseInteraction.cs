using System;
using UnityEngine;
using Apis.Utilities;

namespace Apis.Stages.Objects
{

    public class SingleUseInteraction : MonoBehaviour,IOnInteract
    {

        private Interaction _interaction;

        private bool isUsed;
        public Interaction Interaction => _interaction ??= Utils.GetComponentInParentAndChild<Interaction>(gameObject);

        private Collider2D _collider;
        private Collider2D Collider => _collider ??= GetComponent<Collider2D>();

        bool CheckUsed()
        {
            return !isUsed;
        }
        private void Awake()
        {
            InteractCheckEvent += CheckUsed;
            isUsed = false;
        }

        public Func<bool> InteractCheckEvent { get; set; }

        public virtual void OnInteract()
        {
            isUsed = true;
            Collider.enabled = false;
            Interaction.OffActive();
        }
    }
}
