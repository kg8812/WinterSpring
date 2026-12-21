using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.Elements
{
    public class UIAsset_Carousel: UIEffector
    {
        public ConstText value;
        [ShowInInspector]
        public List<int> CarList = new();
        [SerializeField] private NavigationMode mode;
        [SerializeField] private int defaultInd;
        private int curInd = 0;
        
        public UnityEvent<int> ValueChanged = new();


        public void MoveTo(int ind)
        {
            if (curInd != ind && 0 <= ind && ind < CarList.Count)
            {
                curInd = ind;
                UpdateValue();
            }
        }

        public void MovePre()
        {
            if (curInd <= 0)
            {
                curInd = CarList.Count - 1;
            }
            else
            {
                curInd--;
            }
            UpdateValue();
        }

        public void MoveNext()
        {
            if (curInd >= CarList.Count - 1)
            {
                curInd = 0;
            }
            else
            {
                curInd++;
            }
            UpdateValue();
        }

        private void UpdateValue()
        {
            value.ChangeId(CarList[curInd]);
            ValueChanged.Invoke(curInd);
        }
        
        
        public override void Control()
        {
            if (mode == NavigationMode.Horizontal)
            {
                if (InputManager.Pressed(Define.UIKey.Left))
                {
                    MovePre();
                } 
                if (InputManager.Pressed(Define.UIKey.Right))
                {
                    MoveNext();
                } 
            }
            else
            {
                if (InputManager.Pressed(Define.UIKey.Up))
                {
                    MovePre();
                } 
                if (InputManager.Pressed(Define.UIKey.Down))
                {
                    MoveNext();
                } 
            }
        }

    }
}